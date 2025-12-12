using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace owd.CustomLaserParameters.Access
{
    public static class scanner_Access
    {
        public static readonly AccessTools.FieldRef<scanner, List<Vector3>> lineRendererPositionsRef =
        AccessTools.FieldRefAccess<scanner, List<Vector3>>("m_lineRendererPositions");
        
        public static readonly AccessTools.FieldRef<scanner, scanner> handScanner =
        AccessTools.FieldRefAccess<scanner, scanner>("m_handScanner");

        public static readonly AccessTools.FieldRef<scanner, bool> inWall =
        AccessTools.FieldRefAccess<scanner, bool>("m_inWall");

        public static readonly AccessTools.FieldRef<scanner, float> burstFireTimer =
        AccessTools.FieldRefAccess<scanner, float>("m_burstFireTimer");

        public static readonly Action<scanner, bool, float> UpdateSounds =
            AccessTools.MethodDelegate<Action<scanner, bool, float>>(
                AccessTools.Method(typeof(scanner), "UpdateSounds")
            );
    }
}
