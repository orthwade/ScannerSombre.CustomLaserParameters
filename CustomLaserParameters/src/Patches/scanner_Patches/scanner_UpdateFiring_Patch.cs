using System.Collections.Generic;
using HarmonyLib;
using owd.CustomLaserParameters.Access;
using UnityEngine;

namespace owd.CustomLaserParameters.Patches
{
    [HarmonyPatch(typeof(scanner), 
    "UpdateFiring")]
    internal static class scanner_UpdateFiring_Patch
    {

        private static bool calledOnce = false;
        private static readonly string postfix = "scanner_UpdateFiring_Patch Postfix: ";
        private static readonly string prefix = "scanner_UpdateFiring_Patch Prefix: ";

        private static class ScannerCircle
        {
            public static readonly List<Vector2> Points;

            static ScannerCircle()
            {
                int steps = 1000;

                Points = new List<Vector2>();

                float half = steps / 2.0f;

                for(int x = 0; x < steps; ++x)
                {
                    for(int y = 0; y < steps; ++y)
                    {
                        float dx = x - half;
                        float dy = y - half;

                        if(dx * dx + dy * dy < half * half)
                        {
                            Points.Add(new Vector2(dx / half, dy / half));
                        }
                    }
                }
            }
        }

        private static void Postfix(scanner __instance)
        {
            if(__instance == null)
            {
                PluginLogger.LogWarning(postfix + "instance null");
                return;
            }
        }
        private static bool InWall(scanner instance)
        {
            return scanner_Access.inWall(instance);
        }
        private static bool Prefix(scanner __instance)
        {
            // return Original(__instance);

            if(__instance == null)
            {
                PluginLogger.LogWarning(prefix + "instance null");
                return true;
            }

            var lineList = scanner_Access.lineRendererPositionsRef(__instance);

            lineList.Clear();

            if (PlayerMovement.Instance == null || PlayerMovement.Instance.IsDead())
            {
                return false;
            }
            if (!__instance.isHandScanner && PlayerMovement.Instance != null)
            {
                scanner_Access.handScanner(__instance) = 
                    PlayerMovement.Instance.m_scannerObj.GetComponent<scanner>();
            }
            if (__instance.m_burstFireCooldown > 0f)
            {
                __instance.m_burstFireCooldown -= Time.deltaTime;
                if (__instance.m_burstFireCooldown <= 0f)
                {
                    AudioEngine.Instance.PostEvent("LIDAR_BurstRecharging_Stop", __instance.gameObject);
                }
            }
            if (CameraMapViewer.Instance.IsActive())
            {
                return false;
            }
            bool flag = __instance.isHandScanner && PlayerMovement.Instance.IsWet;
            if (__instance.playerControlled)
            {
                if (__instance.inputManager)
                {
                    __instance.inputManager.UpdateFiring();
                    if (Headset.Instance && !Headset.Instance.IsLogOpen() && 
                    __instance.inputManager.BurstFireTriggered() && 
                    !flag && 
                    !InWall(__instance))
                    {
                        if (__instance.m_burstFireCooldown <= 0f)
                        {
                            __instance.m_burstFireCooldown = scanner.BurstFireCooldown;
                            scanner_Access.burstFireTimer(__instance) = 5.0f;
                            Headset.Instance.SetTooltipActive(Headset.TooltipType.Burst, true);
                            AudioEngine.Instance.PostEvent("LIDAR_Burst", __instance.gameObject);
                        }
                        else
                        {
                            AudioEngine.Instance.PostEvent("LIDAR_BurstCannotRecharge", __instance.gameObject);
                        }
                        return false;
                    }
                }
                else
                {
                    Debug.Log("No ScannerInputManager set for this playerController scanner");
                }
            }
            bool flag2 = __instance.IsFiring(false) && !flag && !scanner_Access.inWall(__instance);
            int num = 0;
            float num2 = 0f;
            if (flag2)
            {
                int raysPerSecond = Conf.RaysPerSecondUpgraded();

                if(__instance.scannerSteps != 17)
                    raysPerSecond = Conf.RaysPerSecond();

                int rayAmount = Mathf.Clamp(Mathf.CeilToInt(raysPerSecond * Time.deltaTime), 1, ScannerCircle.Points.Count);

                for (int i = 0; i < rayAmount; i++)
                {
                    // pick a random precomputed dot
                    Vector2 dot = ScannerCircle.Points[Random.Range(0, ScannerCircle.Points.Count)];

                    // Assume base scanner aperture used to precompute points
                    float baseAperture = 3.0f; // or whatever default scanner aperture was at game start

                    float scale = __instance.apertureInfo.size / baseAperture;

                    // apply scale and jitter per ray
                    float angleX = dot.x * scale * Random.Range(1f - __instance.randomFactor, 1f + __instance.randomFactor);
                    float angleY = dot.y * scale * Random.Range(1f - __instance.randomFactor, 1f + __instance.randomFactor);

                    // reset rotation
                    __instance.laserEmitter.transform.rotation = __instance.transform.rotation;

                    // rotate emitter
                    __instance.laserEmitter.transform.RotateAround(__instance.transform.position, __instance.transform.up, angleX);
                    __instance.laserEmitter.transform.RotateAround(__instance.transform.position, __instance.transform.right, angleY);

                    // fire laser
                    Vector3 origin = __instance.transform.position;
                    Vector3 dir = __instance.laserEmitter.transform.forward;

                    lineList.Add(origin + dir * 100f);

                    if (__instance.EmitLaser(origin, dir, out Vector3 hit, false))
                    {
                        lineList[lineList.Count - 1] = hit;
                        num2 += (hit - origin).magnitude;
                    }
                    else num2 += 100f;

                    num++;
                }

                num2 /= rayAmount;
            }
            scanner_Access.UpdateSounds(__instance, flag2, num2);
            if (flag && __instance.playerControlled && __instance.inputManager.FireScannerDown)
            {
                AudioEngine.Instance.PostEvent("LIDAR_Broken", __instance.gameObject);
            }
            
        


            return false;
        }

        private static int scannerStepsCache = -1;        

        private static int num6_Cache = -1;

        private static bool Original(scanner __instance)
        {
            if(__instance == null)
            {
                PluginLogger.LogWarning(prefix + "instance null");
                return true;
            }

            var lineList = scanner_Access.lineRendererPositionsRef(__instance);

            lineList.Clear();

            if (PlayerMovement.Instance == null || PlayerMovement.Instance.IsDead())
            {
                return false;
            }
            if (!__instance.isHandScanner && PlayerMovement.Instance != null)
            {
                scanner_Access.handScanner(__instance) = 
                    PlayerMovement.Instance.m_scannerObj.GetComponent<scanner>();
            }
            if (__instance.m_burstFireCooldown > 0f)
            {
                __instance.m_burstFireCooldown -= Time.deltaTime;
                if (__instance.m_burstFireCooldown <= 0f)
                {
                    AudioEngine.Instance.PostEvent("LIDAR_BurstRecharging_Stop", __instance.gameObject);
                }
            }
            if (CameraMapViewer.Instance.IsActive())
            {
                return false;
            }
            bool flag = __instance.isHandScanner && PlayerMovement.Instance.IsWet;
            if (__instance.playerControlled)
            {
                if (__instance.inputManager)
                {
                    __instance.inputManager.UpdateFiring();
                    if (Headset.Instance && !Headset.Instance.IsLogOpen() && 
                    __instance.inputManager.BurstFireTriggered() && 
                    !flag && 
                    !InWall(__instance))
                    {
                        if (__instance.m_burstFireCooldown <= 0f)
                        {
                            __instance.m_burstFireCooldown = scanner.BurstFireCooldown;
                            scanner_Access.burstFireTimer(__instance) = 5.0f;
                            Headset.Instance.SetTooltipActive(Headset.TooltipType.Burst, true);
                            AudioEngine.Instance.PostEvent("LIDAR_Burst", __instance.gameObject);
                        }
                        else
                        {
                            AudioEngine.Instance.PostEvent("LIDAR_BurstCannotRecharge", __instance.gameObject);
                        }
                        return false;
                    }
                }
                else
                {
                    Debug.Log("No ScannerInputManager set for this playerController scanner");
                }
            }
            bool flag2 = __instance.IsFiring(false) && !flag && !scanner_Access.inWall(__instance);
            int num = 0;
            float num2 = 0f;
            if (flag2)
            {
                __instance.laserEmitter.transform.position = __instance.transform.position;
                float num3 = (float)(__instance.scannerSteps * __instance.scannerSteps);
                float num4 = 0.016666668f;
                int num5 = __instance.scannerSteps * __instance.scannerSteps;
                int num6 = Mathf.Clamp((int)(num3 / num4 * Time.deltaTime), 0, (int)((float)num5 * 1.5f));
                int i = 0;

                if(num6_Cache != num6)
                {
                    num6_Cache = num6;
                    PluginLogger.LogInfo(prefix + $"New num6: {num6_Cache}");
                }

                if(scannerStepsCache != __instance.scannerSteps)
                {
                    scannerStepsCache = __instance.scannerSteps;
                    PluginLogger.LogInfo(prefix + $"New scannerSteps: {scannerStepsCache}");
                }


                while (i < num6)
                {
                    i++;
                    int num7 = UnityEngine.Random.Range(0, num5);
                    int num8 = num7 % __instance.scannerSteps;
                    int num9 = num7 % num5 / __instance.scannerSteps;
                    __instance.laserEmitter.transform.rotation = __instance.transform.rotation;
                    float num10 = UnityEngine.Random.Range(1f - __instance.randomFactor, 1f + __instance.randomFactor);
                    float num11 = UnityEngine.Random.Range(1f - __instance.randomFactor, 1f + __instance.randomFactor);
                    __instance.laserEmitter.transform.RotateAround(__instance.transform.position, __instance.transform.up, ((float)num8 / (float)__instance.scannerSteps - 0.5f) * __instance.apertureInfo.size * num10);
                    __instance.laserEmitter.transform.RotateAround(__instance.transform.position, __instance.transform.right, ((float)num9 / (float)__instance.scannerSteps - 0.5f) * -__instance.apertureInfo.size * num11);
                    float num12 = Mathf.Sqrt(Mathf.Pow((float)(num8 - __instance.scannerSteps / 2), 2f) + Mathf.Pow((float)(num9 - __instance.scannerSteps / 2), 2f));
                    if (num12 < (float)(__instance.scannerSteps / 2))
                    {
                        Vector3 position = __instance.transform.position;
                        Vector3 forward = __instance.laserEmitter.transform.forward;
                        lineList.Add(position + forward * 100f);
                        Vector3 vector;
                        if (__instance.EmitLaser(position, forward, out vector, false))
                        {
                            lineList[lineList.Count - 1] = vector;
                            float magnitude = (vector - position).magnitude;
                            num2 += magnitude;
                        }
                        else
                        {
                            num2 += 100f;
                        }
                        num++;
                    }
                }
                num2 /= (float)num6;
            }
            scanner_Access.UpdateSounds(__instance, flag2, num2);
            if (flag && __instance.playerControlled && __instance.inputManager.FireScannerDown)
            {
                AudioEngine.Instance.PostEvent("LIDAR_Broken", __instance.gameObject);
            }
            
        


            return false;
        }

        
    }
}
