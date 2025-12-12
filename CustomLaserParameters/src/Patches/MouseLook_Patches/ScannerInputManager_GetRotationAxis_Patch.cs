// using HarmonyLib;
// using UnityEngine;

// namespace owd.CustomLaserParameters.Patches
// {
//     [HarmonyPatch(typeof(ScannerInputManager), "GetRotationAxis")]
//     internal static class ScannerInputManager_GetRotationAxis_Patch
//     {
//         private static readonly string postfix = "ScannerInputManager_GetRotationAxis_Patch Postfix: ";
//         private static readonly string prefix = "ScannerInputManager_GetRotationAxis_Patch Prefix: ";

//         private static void Postfix(ref Vector3 __result)
//         {
//             if(ScannerInputManager.CurrentInputType == ScannerInputManager.InputType.KeyboardAndMouse)
//                 return;

//             float k = Time.deltaTime * 300.0f;
//             __result.x *= k;
//             __result.z *= k;
//         }
//     }
// }
