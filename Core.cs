using MelonLoader;
using UnityEngine;
using UnityEngine.InputSystem;

[assembly: MelonInfo(typeof(SR2FovChanger.FovMod), "SR2FovChanger", "1.0.0", "huoyan1231", null)]
[assembly: MelonGame("MonomiPark", "SlimeRancher2")]

namespace SR2FovChanger
{
    public class FovMod : MelonMod
    {
        private MelonPreferences_Category _category;
        private MelonPreferences_Entry<float> _targetFovEntry;
        private Camera _cachedCamera;
        private const string TargetCameraName = "PlayerCameraKCC";

        public override void OnInitializeMelon()
        {
            _category = MelonPreferences.CreateCategory("FovSettings", "FOV 设置");
            _targetFovEntry = _category.CreateEntry("TargetFOV", 110f, "目标 FOV");
            _category.SaveToFile();
            MelonLogger.Msg("Mod 已加载。按 F5 可热重载配置。");
        }

        public override void OnUpdate()
        {
            // ============================================
            // 修复点：使用新输入系统检测 F5
            // ============================================
            // 旧代码 (会导致崩溃): if (Input.GetKeyDown(KeyCode.F5))

            // 新代码 (正确写法):
            if (Keyboard.current != null && Keyboard.current.f5Key.wasPressedThisFrame)
            {
                // 1. 强制重新读取配置
                MelonPreferences.Load();

                float newFov = _targetFovEntry.Value;
                MelonLogger.Msg($"[热重载] 重新读取配置... 目标 FOV: {newFov}");

                // 2. 强制应用
                if (_cachedCamera != null)
                {
                    _cachedCamera.fieldOfView = newFov;
                    MelonLogger.Msg("[手动] FOV 已强制刷新！");
                }
                else
                {
                    AttemptToFindAndSetCamera();
                }
            }

            // 智能单次加载逻辑保持不变
            if (_cachedCamera == null)
            {
                AttemptToFindAndSetCamera();
            }
        }

        private void AttemptToFindAndSetCamera()
        {
            GameObject camObj = GameObject.Find(TargetCameraName);
            if (camObj != null)
            {
                _cachedCamera = camObj.GetComponent<Camera>();
                if (_cachedCamera != null)
                {
                    float target = _targetFovEntry.Value;
                    _cachedCamera.fieldOfView = target;
                    MelonLogger.Msg($"[自动] 摄像机捕获，FOV 初始化为: {target}");
                }
            }
        }
    }
}