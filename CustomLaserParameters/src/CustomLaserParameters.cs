using BepInEx;
using HarmonyLib;

namespace owd.CustomLaserParameters
{
    [BepInPlugin("com.owd.ScannerSombre.CustomLaserParameters", "CustomLaserParameters", "0.1.0")]
    public class CustomLaserParameters : BaseUnityPlugin
    {
        internal static CustomLaserParameters Instance;

        private void Awake()
        {
            Instance = this;

            PluginLogger.Init(Config);

            Conf.Init(Config);
            PluginLogger.LogInfo("CustomLaserParameters loaded!");

            new Harmony("com.owd.ScannerSombre.CustomLaserParameters").PatchAll();
        }
    }
}
