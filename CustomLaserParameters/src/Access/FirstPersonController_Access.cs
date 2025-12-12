// using HarmonyLib;
// using UnityStandardAssets.Characters.FirstPerson;

// namespace owd.CustomLaserParameters.Access
// {
//     public static class FirstPersonController_Access
//     {
//         public static readonly AccessTools.FieldRef<FirstPersonController, bool> jumpRef =
//         AccessTools.FieldRefAccess<FirstPersonController, bool>("m_Jump");
        
//         public static bool IsJumping(FirstPersonController __instance)
//         {
//             if(__instance == null)
//             {
//                 PluginLogger.LogError("FirstPersonController_Access.IsJumping FirstPersonController __instance is null");
//                 return false;
//             }

//             return jumpRef(__instance);
//         }
//     }
// }
