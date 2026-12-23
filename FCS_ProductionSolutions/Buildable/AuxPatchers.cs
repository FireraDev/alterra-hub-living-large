using System;
using System.Linq;
using System.Text;
using FCS_AlterraHub.Model.Converters;

namespace FCS_ProductionSolutions.Buildable
{
    internal static class AuxPatchers
    {
        private const string ModKey = "APS";
        private static StringBuilder _sb = new StringBuilder();




        private static string GetLanguage(string key)
        {
            var value = $"{ModKey}_{key}";
            return Language.main.Get(value);
        }

        internal static string Stop()
        {
            return GetLanguage( "Stop");
        }
        
        internal static string Scan()
        {
            return GetLanguage("Scan");
        }

        public static string InventoryFull()
        {
            return Language.main.Get("InventoryFull");
        }

        internal static string HarvesterBackButtonDesc()
        {
            return GetLanguage("HHBackButtonDesc");
        }

        internal static string HarvesterBackButton()
        {
            return GetLanguage("HHBackButton");
        }

        public static string PressKeyToOperate(string buttonName,string modName)
        {
            return String.Format(GetLanguage("PressKeyToOperate"),buttonName,modName);
        }

        public static string HarvesterToggleLight()
        {

             
            return GetLanguage("ToggleLight");
        }

        public static string HarvesterToggleLightDesc()
        {
            return GetLanguage("ToggleLightDesc");
        }

        public static string PowerUsagePerSecondFormat(float amount)
        {
            return string.Format(GetLanguage("PowerUsagePerSecondFormat"),amount);
        }
        public static string GenerationTimeFormat(float amount)
        {
            return string.Format(GetLanguage("GenerationTimeFormat"), TimeConverters.SecondsToHMS(amount));
        }

        public static string GenerationTimeMinutesOnlyFormat(float amount)
        {
            return string.Format(GetLanguage("GenerationTimeFormat"), TimeConverters.SecondsToMS(amount));
        }

        public static string MatterAnalyzerHasItems()
        {
            return GetLanguage("MatterAnalyzerHasItems");
        }

        public static string PleaseClearReplicatorSlot()
        {
            return GetLanguage("PleaseClearReplicatorSlot");
        }

        public static string NotBuildOnBase()
        {
            return GetLanguage("NotBuildOnBase");
        }

        public static string HarvesterSpeedToggle()
        {
            return GetLanguage("HarvesterSpeedToggle");
        }

        public static string HarvesterSpeedToggleDesc()
        {
            return GetLanguage("HarvesterSpeedToggleDesc");
        }

        public static string HarvesterAddSample()
        {
            return GetLanguage("HarvesterAddSample");
        }

        public static string HarvesterAddSampleDesc()
        {
            return GetLanguage("HarvesterAddSampleDesc");
        }

        public static string HarvesterDeleteSample()
        {
            return GetLanguage("HarvesterDeleteSample");
        }

        public static string HarvesterDeleteSampleDesc()
        {
            return GetLanguage("HarvesterDeleteSampleDesc");
        }

        public static string AutocrafterItemIsBeingCrafted()
        {
            return GetLanguage("AutocrafterItemIsBeingCrafted");
        }

        public static string AutocrafterItemsOnBelt()
        {
            return GetLanguage("AutocrafterItemsOnBelt");
        }

        public static string CannotSetStandByHasConnections(string otherCrafterId)
        {
            return string.Format(GetLanguage("CannotSetStandByHasConnections"),otherCrafterId);
        }

        public static string ClickToEdit()
        {
            return Language.main.Get("SubmarineNameEditLabel");
        }

        public static string PleaseClearHarvesterSlot()
        {
            return GetLanguage("PleaseClearHarvesterSlot");
        }
        
        public static string FilterPageInformation(bool focusToggleValue, bool blackListToggleValue, int focusCount)
        {
            return string.Format(GetLanguage("FilterPageInformation"), focusToggleValue ? "On" : "Off", blackListToggleValue ? "On" : "Off", focusCount);
        }

        public static string ClearSlotLongPress()
        {
            return GetLanguage("ClearSlotLongPress");

        }

        public static string StandbyTxt(string[] name)
        {

            _sb.Clear();
            for (int i = 0; i < name.Length; i++)
            {
                _sb.Append(name[i]);

                if (i != name.Length - 1)
                {
                    _sb.Append(",");
                }
            }

            return string.Format(GetLanguage("AutocrafterStandbyTxt"),_sb);
        }

        public static string AutocrafterHoverInformation(bool isStandBy, bool isRecursiveOperation, bool isLimitedOperation, Vector2int amount)
        {

            return string.Format(GetLanguage("AutocrafterHoverInformation"), isStandBy,isRecursiveOperation,isLimitedOperation, string.Format(GetLanguage("CraftAmount"), amount.x, amount.y));
        }
    }
}
