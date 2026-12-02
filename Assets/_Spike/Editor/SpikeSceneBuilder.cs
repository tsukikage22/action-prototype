using System.Linq;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Spike.Editor
{
    /// <summary>
    /// 試作用シーンをコードから組み立てる．何度実行しても同じシーンで上書きする．
    /// メニュー「Spike/Build Scene」または Unity CLI の script eval から呼ぶ．
    /// </summary>
    public static class SpikeSceneBuilder
    {
        const string Root = "Assets/_Spike";
        const string ScenePath = Root + "/Scenes/SpikeScene.unity";
        const string MaterialFolder = Root + "/Materials";
        const string InputActionsPath = "Assets/InputSystem_Actions.inputactions";

        [MenuItem("Spike/Build Scene")]
        public static void Build()
        {
            EnsureFolder(Root, "Scenes");
            EnsureFolder(Root, "Materials");

            var groundMat = CreateOrUpdateMaterial("SpikeGround", new Color(0.55f, 0.58f, 0.6f));
            var obstacleMat = CreateOrUpdateMaterial("SpikeObstacle", new Color(0.85f, 0.55f, 0.3f));
            var playerMat = CreateOrUpdateMaterial("SpikePlayer", new Color(0.3f, 0.55f, 0.9f));

            // Main Camera と Directional Light が入った状態で作る
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // NewScene は未使用アセットを解放するので，参照はシーンを作った後に読み込む
            // （先に読むと破棄済みのオブジェクトを代入することになり，fileID: 0 で保存される）
            var move = FindActionReference("Player/Move");
            var jump = FindActionReference("Player/Jump");
            var look = FindActionReference("Player/Look");

            BuildLevel(groundMat, obstacleMat);
            var player = BuildPlayer(playerMat, move, jump, out var cameraTarget);
            BuildCamera(scene, cameraTarget, look);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Spike] Scene built: {ScenePath} (player: {player.name})");
        }

        static void BuildLevel(Material groundMat, Material obstacleMat)
        {
            CreateBox("Ground",new Vector3(0f, -0.5f, 0f), new Vector3(40f, 1f, 40f), groundMat);

            var obstacles = new GameObject("Obstacles");
            // (位置 XZ, サイズ)．Y は高さの半分にして床に置く
            (Vector2 xz, Vector3 size)[] boxes =
            {
                (new Vector2(4f, 6f), new Vector3(1f, 1f, 1f)),       // 飛び乗れる小箱
                (new Vector2(-5f, 4f), new Vector3(2f, 2f, 2f)),      // ジャンプでは届かない箱
                (new Vector2(6f, -4f), new Vector3(3f, 0.3f, 3f)),    // 歩いて上れる段差
                (new Vector2(-6f, -6f), new Vector3(4f, 3f, 1f)),     // 壁
                (new Vector2(0f, 12f), new Vector3(6f, 1.2f, 2f)),    // 横長の台
                (new Vector2(10f, 8f), new Vector3(2f, 4f, 2f)),      // 柱
            };
            for (var i = 0; i < boxes.Length; i++)
            {
                var (xz, size) = boxes[i];
                var box = CreateBox($"Box_{i}", new Vector3(xz.x, size.y * 0.5f, xz.y), size, obstacleMat);
                box.transform.SetParent(obstacles.transform, true);
            }
        }

        static GameObject BuildPlayer(
            Material playerMat, InputActionReference move, InputActionReference jump, out Transform cameraTarget)
        {
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 1f, 0f);
            player.GetComponent<MeshRenderer>().sharedMaterial = playerMat;

            // CharacterController 自体がカプセルの当たり判定を持つので，プリミティブの Collider は外す
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
            var cc = player.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.radius = 0.5f;
            cc.center = Vector3.zero;

            // 向きが分かるように前方に小さな目印を付ける
            var nose = GameObject.CreatePrimitive(PrimitiveType.Cube);
            nose.name = "Nose";
            Object.DestroyImmediate(nose.GetComponent<BoxCollider>());
            nose.transform.SetParent(player.transform, false);
            nose.transform.localPosition = new Vector3(0f, 0.5f, 0.5f);
            nose.transform.localScale = new Vector3(0.3f, 0.2f, 0.3f);

            var controller = player.AddComponent<SpikePlayerController>();
            var so = new SerializedObject(controller);
            so.FindProperty("moveAction").objectReferenceValue = move;
            so.FindProperty("jumpAction").objectReferenceValue = jump;
            so.ApplyModifiedPropertiesWithoutUndo();

            var target = new GameObject("CameraTarget").transform;
            target.SetParent(player.transform, false);
            target.localPosition = new Vector3(0f, 0.6f, 0f);
            cameraTarget = target;

            return player;
        }

        static void BuildCamera(UnityEngine.SceneManagement.Scene scene, Transform cameraTarget, InputActionReference look)
        {
            var mainCamera = scene.GetRootGameObjects()
                .Select(go => go.GetComponent<Camera>())
                .First(c => c != null);
            mainCamera.gameObject.AddComponent<CinemachineBrain>();

            var go = new GameObject("CinemachineCamera");
            var vcam = go.AddComponent<CinemachineCamera>();
            vcam.Target.TrackingTarget = cameraTarget; // LookAt は TrackingTarget を使う（CustomLookAtTarget = false）
            vcam.Lens.FieldOfView = 55f;

            var orbital = go.AddComponent<CinemachineOrbitalFollow>();
            orbital.OrbitStyle = CinemachineOrbitalFollow.OrbitStyles.Sphere;
            orbital.Radius = 6f;
            // 既定の WorldSpace のまま．プレイヤーが向きを変えてもカメラは回らない
            orbital.TrackerSettings.BindingMode = Unity.Cinemachine.TargetTracking.BindingMode.WorldSpace;
            orbital.VerticalAxis.Range = new Vector2(-20f, 70f);
            orbital.VerticalAxis.Value = 15f;
            orbital.VerticalAxis.Center = 15f;

            go.AddComponent<CinemachineRotationComposer>();

            var deoccluder = go.AddComponent<CinemachineDeoccluder>();
            deoccluder.CollideAgainst = 1; // Default レイヤー
            deoccluder.IgnoreTag = "Player";
            deoccluder.MinimumDistanceFromTarget = 0.3f;
            deoccluder.AvoidObstacles = new CinemachineDeoccluder.ObstacleAvoidance
            {
                Enabled = true,
                DistanceLimit = 0f,
                MinimumOcclusionTime = 0f,
                CameraRadius = 0.2f,
                Strategy = CinemachineDeoccluder.ObstacleAvoidance.ResolutionStrategy.PullCameraForward,
                MaximumEffort = 4,
                SmoothingTime = 0f,
                Damping = 0.2f,
                DampingWhenOccluded = 0.1f,
            };

            var axisController = go.AddComponent<CinemachineInputAxisController>();
            axisController.IgnoreTimeScale = true; // カメラ操作はヒットストップの影響を受けない
            axisController.SynchronizeControllers();
            foreach (var c in axisController.Controllers)
            {
                var isLook = c.Name.StartsWith("Look Orbit");
                c.Enabled = isLook;
                c.Input.InputAction = isLook ? look : null;
                // マウス・スティックを上に動かしたらカメラが上から見下ろす向き（Y は反転）
                c.Input.Gain = c.Name.EndsWith("Y") ? -1f : 1f;
                c.Input.CancelDeltaTime = false; // 度/秒への換算は SpikeLookInputScaler で行う
            }
            EditorUtility.SetDirty(axisController);

            go.AddComponent<SpikeLookInputScaler>();
        }

        static GameObject CreateBox(string name, Vector3 position, Vector3 size, Material material)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.position = position;
            box.transform.localScale = size;
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
            return box;
        }

        static Material CreateOrUpdateMaterial(string name, Color color)
        {
            var path = $"{MaterialFolder}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static InputActionReference FindActionReference(string mapAndAction)
        {
            var reference = AssetDatabase.LoadAllAssetsAtPath(InputActionsPath)
                .OfType<InputActionReference>()
                .FirstOrDefault(r => r.name == mapAndAction);
            if (reference == null)
                throw new System.InvalidOperationException(
                    $"InputActionReference '{mapAndAction}' not found in {InputActionsPath}");
            return reference;
        }

        static void EnsureFolder(string parent, string child)
        {
            if (!AssetDatabase.IsValidFolder($"{parent}/{child}"))
                AssetDatabase.CreateFolder(parent, child);
        }
    }
}
