using BepInEx.Configuration;

namespace owd.CustomLaserParameters
{
    internal static class Conf
    {
        // private static ConfigEntry<bool> enabled = null;

        private static ConfigEntry<bool> logEmitLaser = null;

        private static ConfigEntry<int> raysPerSecond = null;
        private static ConfigEntry<int> raysPerSecondUpgraded = null;

        public static void Init(ConfigFile config)
        {
            // logEmitLaser = config.Bind(
            //     "General",
            //     "LogEmitLaser",
            //     true,
            //     new ConfigDescription(
            //         "",
            //         null,
            //         new ConfigurationManagerAttributes { Order = -2 }
            //     )
            // );
            
            raysPerSecond = config.Bind(
                "General",
                "RaysPerSecond",
                7260,
                new ConfigDescription(
                    "",
                    new AcceptableValueRange<int>(7260 / 10, 7260 * 2),
                    new ConfigurationManagerAttributes { Order = -2 }
                )
            );

            raysPerSecondUpgraded = config.Bind(
                "General",
                "RaysPerSecondUpgraded",
                17340,
                new ConfigDescription(
                    "",
                    new AcceptableValueRange<int>(17340 / 10, 17340 * 2),
                    new ConfigurationManagerAttributes { Order = -3 }
                )
            );
            
            // enabled.SettingChanged += (_, __) =>
            // {
                
            // };
        }

        public static bool LogEmitLaser()
        {
            if(logEmitLaser == null)
            {
                return false;
            }

            return logEmitLaser.Value;
        }

        public static int RaysPerSecond()
        {
            if(raysPerSecond == null)
            {
                return 1;
            }

            return raysPerSecond.Value;
        }

        public static int RaysPerSecondUpgraded()
        {
            if(raysPerSecondUpgraded == null)
            {
                return 1;
            }

            return raysPerSecondUpgraded.Value;
        }

        public static bool IsEnabled()
        {
            // if(enabled == null)
            // {
            //     return false;
            // }

            // return enabled.Value;

            return true;
        }
    }
}
