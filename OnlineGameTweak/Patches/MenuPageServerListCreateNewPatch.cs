#pragma warning disable CS0108

using HarmonyLib;

namespace OnlineGameTweak.Patches
{
    [HarmonyPatch(typeof(MenuPageServerListCreateNew), "ButtonConfirm")]
    internal class MenuPageServerListCreateNewPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(ref MenuPageServerListCreateNew __instance)
        {
            if (Configuration.Enabled.Value)
            {
                Plugin.IsPublic = true;

                DataDirector.instance.networkServerName = __instance.menuTextInput.textCurrent;
                SemiFunc.MainMenuSetMultiplayer();
                MenuManager.instance.PageCloseAll();
                MenuManager.instance.PageOpen(MenuPageIndex.Saves, false);
                Plugin.Logger.LogInfo("ButtonConfirm intercepted.");

                return false;
            }

            return true;
        }
    }
}
