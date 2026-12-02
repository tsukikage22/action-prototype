using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Spike
{
    /// <summary>
    /// 試作用：1つの Look アクションに混在するマウス（1フレームの移動量）とスティック（-1〜1 の値）を，
    /// どちらも「度/秒」に揃えて CinemachineInputAxisController に渡す．
    /// Cinemachine 既定の入力アセットはバインドごとのプロセッサで同じことをしているが，
    /// プロジェクトの InputSystem_Actions は共有アセットなので書き換えず，ここで吸収する．
    /// カメラ操作はヒットストップ中も止めたくないので unscaledDeltaTime を使う
    /// （CinemachineInputAxisController.IgnoreTimeScale も true にしておく）．
    /// </summary>
    [RequireComponent(typeof(CinemachineInputAxisController))]
    public sealed class SpikeLookInputScaler : MonoBehaviour
    {
        [SerializeField, Tooltip("マウス1ピクセルあたりの回転量（度）")]
        float mouseDegreesPerPixel = 0.1f;

        [SerializeField, Tooltip("スティックを倒し切った時の回転速度（度/秒）")]
        float stickDegreesPerSecond = 180f;

        CinemachineInputAxisController axisController;

        void OnEnable()
        {
            axisController = GetComponent<CinemachineInputAxisController>();
            axisController.ReadControlValueOverride = ReadScaled;
        }

        void OnDisable()
        {
            if (axisController != null)
                axisController.ReadControlValueOverride = null;
        }

        float ReadScaled(
            InputAction action,
            IInputAxisOwner.AxisDescriptor.Hints hint,
            Object context,
            CinemachineInputAxisController.Reader.ControlValueReader defaultReader)
        {
            var raw = defaultReader(action, hint, context, null);

            if (action.activeControl?.device is Pointer)
            {
                var dt = Time.unscaledDeltaTime;
                return dt > 0f ? raw * mouseDegreesPerPixel / dt : 0f;
            }

            return raw * stickDegreesPerSecond;
        }
    }
}
