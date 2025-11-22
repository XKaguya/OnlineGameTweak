using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace OnlineGameTweak
{
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency("nickklmao.menulib", BepInDependency.DependencyFlags.HardDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public new static ManualLogSource Logger;
        public static Plugin Instance;

        private const string Name = "OnlineGameTweak";
        const string Guid = "Kaguya.Repo.OnlineGameTweak";
        const string Version = "1.0.1";

        public static GameObject TextInstance;
        public static TextMeshProUGUI ValueText;
        public static bool IsPublic;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }

            Logger = BepInEx.Logging.Logger.CreateLogSource(Name);
            Configuration.Init(Config);

            var harmony = new Harmony(Guid);
            harmony.PatchAll();

            Logger.LogInfo($"PublicGameContinueSave has loaded. Version {Version}");
        }
    }
}