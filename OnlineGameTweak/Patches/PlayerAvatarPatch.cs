using HarmonyLib;
using Photon.Pun;
using TMPro;
using UnityEngine;

namespace OnlineGameTweak.Patches
{
    [HarmonyPatch(typeof(PlayerAvatar), "Update")]
    internal class PlayerAvatarPatch
    {
        [HarmonyPostfix]
        public static void Postfix()
        {
            if (!Configuration.ShowPing.Value)
            {
                return;
            }

            if (!SemiFunc.RunIsLevel())
            {
                return;
            }

            if (Plugin.TextInstance == null)
            {
                GameObject hud = GameObject.Find("Game Hud");
                GameObject haul = GameObject.Find("Tax Haul");

                TMP_FontAsset font = haul.GetComponent<TMP_Text>().font;
                Plugin.TextInstance = new GameObject();
                Plugin.TextInstance.SetActive(false);
                Plugin.TextInstance.name = "Ping HUD";
                Plugin.TextInstance.AddComponent<TextMeshProUGUI>();

                Plugin.ValueText = Plugin.TextInstance.GetComponent<TextMeshProUGUI>();
                Plugin.ValueText.font = font;
                Plugin.ValueText.color = new Vector4(0.7882f, 0.9137f, 0.902f, 1);
                Plugin.ValueText.fontSize = 24f;
                Plugin.ValueText.enableWordWrapping = false;
                Plugin.ValueText.alignment = TextAlignmentOptions.BaselineRight;
                Plugin.ValueText.horizontalAlignment = HorizontalAlignmentOptions.Right;
                Plugin.ValueText.verticalAlignment = VerticalAlignmentOptions.Baseline;

                Plugin.TextInstance.transform.SetParent(hud.transform, false);
                RectTransform component = Plugin.TextInstance.GetComponent<RectTransform>();
                SetCoordinates(component);

                return;
            }

            if (Plugin.ValueText != null)
            {
                int ping = PhotonNetwork.GetPing();
                RectTransform component = Plugin.TextInstance.GetComponent<RectTransform>();
                SetCoordinates(component);

                Plugin.ValueText.SetText($"Ping {ping}");
                Plugin.TextInstance.SetActive(true);
            }
        }

        private static void SetCoordinates(RectTransform component)
        {
            component.pivot = new Vector2(1f, 1f);
            component.anchoredPosition = new Vector2(1f, -1f);
            component.anchorMin = new Vector2(0f, 0f);
            component.anchorMax = new Vector2(1f, 0f);
            component.sizeDelta = new Vector2(0f, 0f);
            component.offsetMax = new Vector2(0, 225f);
            component.offsetMin = new Vector2(0f, 225f);
        }
    }
}
