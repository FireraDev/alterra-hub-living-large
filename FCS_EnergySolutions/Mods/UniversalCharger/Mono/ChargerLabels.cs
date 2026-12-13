using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FCS_EnergySolutions.Mods.UniversalCharger.Mono
{
    internal static class ChargerLabels
    {
        internal static TextMeshProUGUI Get(GameObject panel)
        {
            var text = panel.GetComponentInChildren<TextMeshProUGUI>(true);
            if (text != null)
                return text;

            var legacy = panel.GetComponentInChildren<Text>(true);
            if (legacy == null)
                return null;

            var label = new GameObject("Charger label", typeof(RectTransform), typeof(TextMeshProUGUI));
            label.transform.SetParent(legacy.transform, false);
            var rect = (RectTransform)label.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            text = label.GetComponent<TextMeshProUGUI>();
            text.text = legacy.text;
            text.color = legacy.color;
            text.fontSize = legacy.fontSize;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            legacy.enabled = false;
            return text;
        }
    }
}
