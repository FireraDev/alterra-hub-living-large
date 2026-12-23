using UnityEngine;

namespace FCS_HomeSolutions.Configuration
{
    internal static class AuxPatchers
    {
        private const string ModKey = "AHS";



        private static string GetLanguage(string key)
        {
            return Language.main.Get(key);
        }

        internal static string Max()
        {
            return GetLanguage($"{ModKey}_Max");
        }

        internal static string High()
        {
            return GetLanguage($"{ModKey}_High");
        }

        internal static string Min()
        {
            return GetLanguage($"{ModKey}_Min");
        }

        internal static string Low()
        {
            return GetLanguage($"{ModKey}_Low");
        }

        public static string GatesOpenMessage()
        {
            return GetLanguage($"{ModKey}_GatesOpenMessage");
        }

        public static string Save()
        {
            return GetLanguage($"{ModKey}_Save");
        }

        public static string SaveLevel()
        {
            return GetLanguage($"{ModKey}_SaveLevel");
        }

        public static string GoingToLevelFormat(string levelName)
        {
            return string.Format(GetLanguage($"{ModKey}_GoingToLevelFormat"),levelName);
        }

        public static string FloorSelect(string levelName)
        {
            return string.Format(GetLanguage($"{ModKey}_FloorSelect"),levelName);
        }

        public static string HoverPadInOperation()
        {
            return GetLanguage($"{ModKey}_HoverPadInOperation");
        }

        public static string UnDockPrawnSuitToEnter()
        {
            return GetLanguage($"{ModKey}_UnDockPrawnSuitToEnter");
        }

        public static string ClickToOpenRecycle(string name)
        {
            return string.Format(GetLanguage($"{ModKey}_ClickToOpen"),name);
        }

        public static string NoRecyclerConnected()
        {
            return GetLanguage($"{ModKey}_NoRecyclerConnected");
        }

        public static string TrashReceptacleDumpLabel()
        {
            return GetLanguage($"{ModKey}_TrashReceptacleDumpLabel");
        }

        public static string TrashRecyclerDumpLabel()
        {
            return GetLanguage($"{ModKey}_TrashRecyclerDumpLabel");
        }

        public static string TrashRecyclerStatusFormat(string item)
        {
            return string.Format(GetLanguage($"{ModKey}_TrashRecyclerStatusFormat"),item);
        }

        public static string Waiting()
        {
            return GetLanguage($"{ModKey}_Waiting");
        }

        public static string TrashRecyclerStorageFormat(int count, int max)
        {
            return string.Format(GetLanguage($"{ModKey}_TrashRecyclerStorageFormat"), count, max);
        }

        public static string Submit()
        {
            return GetLanguage($"{ModKey}_Submit");
        }

        public static string ToBaseNotEnoughPower()
        {
            return GetLanguage($"{ModKey}_ToBaseNotEnoughPower");
        }

        public static string BaseNotEnoughPower()
        {
            return GetLanguage($"{ModKey}_BaseNotEnoughPower");
        }

        public static string HomeNetworkToggle()
        {
            return GetLanguage($"{ModKey}_HomeNetworkToggle");
        }

        public static string HomeNetworkToggleDesc()
        {
            return GetLanguage($"{ModKey}_HomeNetworkToggleDesc");
        }

        public static string GlobalNetworkToggle()
        {
            return GetLanguage($"{ModKey}_GlobalNetworkToggle");
        }

        public static string GlobalNetworkToggleDesc()
        {
            return GetLanguage($"{ModKey}_GlobalNetworkToggleDesc");
        }

        public static string Rename()
        {
            return GetLanguage($"{ModKey}_Rename");
        }

        public static string RenameDesc()
        {
            return GetLanguage($"{ModKey}_RenameDesc");
        }

        public static string AddToGlobalNetworkToggle()
        {
            return GetLanguage($"{ModKey}_AddToGlobalNetworkToggle");
        }

        public static string AddToGlobalNetworkToggleDesc()
        {
            return GetLanguage($"{ModKey}_AddToGlobalNetworkToggleDesc");
        }

        public static string LocationFormat(Vector3 position)
        {
            return string.Format(GetLanguage($"{ModKey}_LocationFormat"), position);
        }

        public static string LocalNetwork()
        {
            return GetLanguage($"{ModKey}_LocalNetwork");
        }

        public static string GlobalNetwork()
        {
            return GetLanguage($"{ModKey}_GlobalNetwork");
        }

        public static string Requirements(float internalTeleportPowerUsage, float globalTeleportPowerUsage)
        {
            return string.Format(GetLanguage($"{ModKey}_RequirementsFormat"), internalTeleportPowerUsage, globalTeleportPowerUsage);
        }

        public static string Confirm()
        {
            return GetLanguage($"{ModKey}_Confirm");
        }

        public static string Cancel()
        {
            return GetLanguage($"{ModKey}_Cancel");
        }

        public static string TeleportCanceledMessage()
        {
            return GetLanguage($"{ModKey}_TeleportCanceledMessage");
        }

        public static string TeleporterConfirmMessage()
        {
            return GetLanguage($"{ModKey}_TeleportConfirmMessage");
        }

        public static string Coordinate()
        {
            return GetLanguage($"{ModKey}_Coordinates");
        }

        public static string PowerAvailable()
        {
            return GetLanguage($"{ModKey}_PowerAvailable");
        }

        public static string CurtainInteractionFormat(string key)
        {
            return string.Format(GetLanguage($"{ModKey}_CurtainInteractionFormat"), key);
        }

        public static string RugInteractionFormat(string key)
        {
            return string.Format(GetLanguage($"{ModKey}_RugInteractionFormat"), key);
        }

        public static string IngredientsFormat(string ingredients)
        {
            return string.Format(GetLanguage($"{ModKey}_IngredientsFormat"), ingredients);
        }

        public static string CookedFoods()
        {
            return GetLanguage($"{ModKey}_CookedFoods");
        }

        public static string CuredFoods()
        {
            return GetLanguage($"{ModKey}_CuredFoods");
        }

        public static string Order()
        {
            return GetLanguage($"{ModKey}_Order");
        }

        public static string CookerInventoryFull()
        {
            return GetLanguage($"{ModKey}_CookerInventoryFull");
        }

        public static string NothingToCook()
        {
            return GetLanguage($"{ModKey}_NothingToCook");
        }

        public static string ClickToRotate()
        {
            return GetLanguage($"{ModKey}_ClickToRotate");
        }
        
        public static string PressToToggleLightFormat(string key1,string key2,string key3,string key4,float intensity,string nightSensorMode)
        {
            return string.Format(GetLanguage($"{ModKey}_PressToToggleLight"),key1,key2,key3,key4,intensity.ToString("F1"),nightSensorMode);
        }

        public static string TVFormat(string key)
        {
            return string.Format(GetLanguage($"{ModKey}_TVFormat"),key);
        }

        public static string TVFormatContinued(string volUp,string volDown)
        {
            return string.Format(GetLanguage($"{ModKey}_TVFormat2"),volUp,volDown);
        }

        public static string NotEnoughWaterForBottle()
        {
            return GetLanguage($"{ModKey}_NotEnoughWaterForBottle");
        }

        public static string ClickToOpenFormatted(string modName)
        {
            return string.Format(GetLanguage($"{ModKey}_ClickToOpenFormatted"), modName);
        }

        public static string ModNotEmptyFormat(string modName)
        {
            return string.Format(GetLanguage($"{ModKey}_ModNotEmptyFormat"), modName);
        }

        public static string FailedToRecycleItemFormat(string techTypeName)
        {
            return string.Format(GetLanguage($"{ModKey}_FailedToRecycleFormat"),techTypeName);
        }

        public static string CannotDeleteLevelFormat(string value)
        {
            return string.Format(GetLanguage($"{ModKey}_CannotDeleteLevelFormat"),value);
        }

        public static string DeleteLevelConfirmation(string level)
        {
            return string.Format(GetLanguage($"{ModKey}_DeleteLevelConfirmation"),level);
        }

        public static string CustomFoods()
        {
            return GetLanguage($"{ModKey}_OtherFoods");
        }

        public static string MovingTo()
        {
            return GetLanguage($"{ModKey}_MovingTo");
        }

        public static string FloorLevel()
        {
            return GetLanguage($"{ModKey}_FloorLevel");
        }

        public static string QuantumPowerBankFull()
        {
            return GetLanguage($"{ModKey}_QuantumPowerBankFull");
        }
    }
}


