// using HarmonyLib;

// namespace owd.CustomLaserParameters.Patches
// {

//     [HarmonyPatch(typeof(PlayerMotor), "Awake")]
//     internal static class PlayerMotor_Awake_Patch
//     {
//         private static readonly string postfix = "PlayerMotor_Awake_Patch Postfix: ";
//         private static readonly string prefix = "PlayerMotor_Awake_Patch Prefix: ";

//         private static bool Prefix(PlayerMotor __instance)
//         {
//             if (__instance == null)
//             {
//                 PluginLogger.LogWarning(prefix + "PlayerMotor instance is null");
//                 return true;
//             }

//             PluginLogger.LogInfo(prefix);

//             __instance.m_useFixedUpdate = false;
            
//             return true;
//         }
//     }
// }
