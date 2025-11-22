using BepInEx.Configuration;

namespace OnlineGameTweak
{
    public class Configuration
    {
        public static ConfigEntry<bool> Enabled { get; private set; }
        public static ConfigEntry<bool> ShowPing { get; private set; }

        public static void Init(ConfigFile config)
        {
            Enabled = config.Bind<bool>(
                "General",
                "Enabled",
                true,
                "Enable this mod."
            );

            ShowPing = config.Bind<bool>(
                "General",
                "ShowPing",
                true,
                "Show real-time ping in game."
            );
        }
    }
}
