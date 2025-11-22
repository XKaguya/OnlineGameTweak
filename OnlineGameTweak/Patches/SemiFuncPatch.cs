using BepInEx;
using HarmonyLib;

namespace OnlineGameTweak.Patches
{
    [HarmonyPatch(typeof(SemiFunc), "MenuActionHostGame")]

    internal class SemiFuncPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(ref string saveFileName, ref List<string> saveFileBackups)
        {
            if (Configuration.Enabled.Value)
            {
                if (!Plugin.IsPublic)
                {
                    Plugin.Logger.LogInfo($"Ignore for private game.");
                    return true;
                }

                RunManager.instance.ResetProgress();
                if (saveFileName != null)
                {
                    Plugin.Logger.LogInfo($"Loading {saveFileName}");
                    SemiFunc.SaveFileLoad(saveFileName, saveFileBackups);
                }
                else
                {
                    Plugin.Logger.LogInfo("New match");
                    SemiFunc.SaveFileCreate();
                }

                GameManager.instance.localTest = false;
                RunManager.instance.waitToChangeScene = true;
                RunManager.instance.ChangeLevel(true, false, RunManager.ChangeLevelType.LobbyMenu);
                GameManager.instance.SetConnectRandom(true);
                RunManager.instance.lobbyJoin = true;

                return false;
            }

            return true;
        }
    }
}