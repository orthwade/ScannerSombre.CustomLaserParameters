// using HarmonyLib;
// using UnityEngine;
// using System.Diagnostics;

// namespace owd.CustomLaserParameters.Patches
// {
//     [HarmonyPatch(typeof(scanner), 
//     "EmitLaser")]
//     internal static class scanner_EmitLaser_Patch
//     {

//         private static bool calledOnce = false;
//         private static readonly string postfix = "scanner_EmitLaser_Patch Postfix: ";

//         private static void Postfix(
//             scanner __instance,
//             Vector3 rayPos,
//             Vector3 rayDir,
//             ref Vector3 hitPos,  // correct ref for "out"
//             bool isBurstScan,
//             ref bool __result
//         )
//         {
//             if(__instance == null)
//             {
//                 PluginLogger.LogWarning(postfix + "instance null");
//                 return;
//             }
//             if (Conf.LogEmitLaser())
//             {
//                 StackTrace stack = new StackTrace(true);

//                 PluginLogger.LogInfo(
//                     $"\n========= EmitLaser CALLED =========\n" +
//                     $"Position      : {rayPos}\n" +
//                     $"Direction     : {rayDir}\n" +
//                     $"HitPos        : {hitPos}\n" +
//                     $"Burst Scan    : {isBurstScan}\n" +
//                     $"Return value  : {__result}\n\n" +
//                     $"--- CALL STACK ---\n{stack}\n" +
//                     $"===================================="
//                 );

//                 calledOnce = true;
//             }
//         }
//     }
// }
