using System;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace FCS_AlterraHub.Model
{
    public class FCSToolTip : MonoBehaviour, ITooltip
    {
        public string Tooltip;
        public Func<string> ToolTipStringDelegate;
        public TechType TechType { get; set; }
        public Func<bool> RequestPermission { get; set; }
        public bool Description { get; set; } = false;
        void Awake() => Destroy(GetComponent<LayoutElement>());

        public bool showTooltipOnDrag => true;

        public void GetTooltip(TooltipData tooltip)
        {
            if (!(RequestPermission?.Invoke() ?? false))
                return;

            if (TechType != TechType.None && !Description)
            {
                TooltipFactory.BuildTech(TechType, !CrafterLogic.IsCraftRecipeUnlocked(TechType), tooltip);
                return;
            }

            string text = TechType != TechType.None
                ? InventoryItemView(TechType)
                : ToolTipStringDelegate?.Invoke() ?? Tooltip;
            tooltip.prefix.Append(text);
        }

        public static string InventoryItemView(TechType techType)
        {
            TooltipFactory.Initialize();
            StringBuilder stringBuilder = new StringBuilder();
            TooltipFactory.WriteTitle(stringBuilder, Language.main.Get(techType));
            TooltipFactory.WriteDescription(stringBuilder, Language.main.Get(TooltipFactory.techTypeTooltipStrings.Get(techType)));
            return stringBuilder.ToString();
        }
    }
}
