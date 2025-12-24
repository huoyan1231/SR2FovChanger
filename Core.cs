using Il2CppMonomiPark.SlimeRancher.Options;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(SR2FovChanger.FovMod), "SR2FovChanger", "1.0.0", "huoyan1231", null)]
[assembly: MelonGame("MonomiPark", "SlimeRancher2")]

namespace SR2FovChanger
{
    public class FovMod : MelonMod
    {
        // 1. 定义配置分类和条目
        private MelonPreferences_Category _configCategory;
        private MelonPreferences_Entry<float> _minFovEntry;
        private MelonPreferences_Entry<float> _maxFovEntry;
        private MelonPreferences_Entry<float> _stepFovEntry;

        public override void OnInitializeMelon()
        {
            // 2. 初始化配置 (会自动创建 UserData/SR2FovChanger.cfg)
            _configCategory = MelonPreferences.CreateCategory("FovSettings", "FOV 设置");
            _minFovEntry = _configCategory.CreateEntry("MinFOV", 10f, "最小 FOV");
            _maxFovEntry = _configCategory.CreateEntry("MaxFOV", 140f, "最大 FOV");
            _stepFovEntry = _configCategory.CreateEntry("StepFOV", 1f, "调节步长");

            // 这是一个好习惯：保存一次以确保文件生成
            _configCategory.SaveToFile();
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            ApplySettings();
        }

        private void ApplySettings()
        {
            // 3. 读取配置 (直接 .Value 就能拿，不需要自己读文件)
            float currentMin = _minFovEntry.Value;
            float currentMax = _maxFovEntry.Value;
            float currentStep = _stepFovEntry.Value;

            var options = Resources.FindObjectsOfTypeAll<ScriptedValueRangeOptionDefinition>();
            foreach (var opt in options)
            {
                if (opt.name == "FieldOfView" || opt._referenceId == "setting.FieldOfView")
                {
                    opt._minValue = currentMin;
                    opt._maxValue = currentMax;
                    opt._valueStep = currentStep;
                    MelonLogger.Msg($"[FOV] 应用设置: {currentMin} - {currentMax} (Step: {currentStep})");
                }
            }
        }
    }
}