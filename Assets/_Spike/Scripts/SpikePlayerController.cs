using UnityEngine;
using UnityEngine.InputSystem;

namespace Spike
{
    /// <summary>
    /// 試作用：CharacterController によるカメラ基準の移動・ジャンプ・重力．
    /// 移動と重力はゲームプレイ時間なので Time.deltaTime（timeScale の影響を受ける）を使う．
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class SpikePlayerController : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] InputActionReference moveAction;
        [SerializeField] InputActionReference jumpAction;

        [Header("Camera（未設定なら Camera.main）")]
        [SerializeField] Transform cameraTransform;

        [Header("Movement")]
        [SerializeField] float moveSpeed = 6f;
        [SerializeField, Tooltip("度/秒")] float turnSpeed = 720f;

        [Header("Jump / Gravity")]
        [SerializeField] float jumpHeight = 1.5f;
        [SerializeField] float gravity = -25f;
        [SerializeField, Tooltip("接地中に押し付ける下向き速度．坂や段差で isGrounded が途切れないようにする")]
        float groundedVerticalVelocity = -2f;

        CharacterController controller;
        float verticalVelocity;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
        }

        void OnEnable()
        {
            moveAction.action.Enable();
            jumpAction.action.Enable();
            SetCursorLocked(true);
        }

        void OnDisable()
        {
            moveAction.action.Disable();
            jumpAction.action.Disable();
            SetCursorLocked(false);
        }

        void Update()
        {
            UpdateCursorLock();

            var input = Vector2.ClampMagnitude(moveAction.action.ReadValue<Vector2>(), 1f);
            var moveDirection = ToCameraRelative(input);

            if (moveDirection.sqrMagnitude > 0.0001f)
            {
                var targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            }

            var grounded = controller.isGrounded;
            if (grounded && verticalVelocity < 0f)
                verticalVelocity = groundedVerticalVelocity;

            if (grounded && jumpAction.action.WasPressedThisFrame())
                verticalVelocity = Mathf.Sqrt(2f * jumpHeight * -gravity);

            verticalVelocity += gravity * Time.deltaTime;

            var velocity = moveDirection * moveSpeed + Vector3.up * verticalVelocity;
            var flags = controller.Move(velocity * Time.deltaTime);

            // 天井に頭をぶつけたら上昇を止める
            if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
                verticalVelocity = 0f;
        }

        /// <summary>入力をカメラの水平方向を基準にしたワールド方向へ変換する．</summary>
        Vector3 ToCameraRelative(Vector2 input)
        {
            if (cameraTransform == null)
                return new Vector3(input.x, 0f, input.y);

            var forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
            var right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
            return forward * input.y + right * input.x;
        }

        static void UpdateCursorLock()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                SetCursorLocked(false);

            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
                SetCursorLocked(true);
        }

        static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
