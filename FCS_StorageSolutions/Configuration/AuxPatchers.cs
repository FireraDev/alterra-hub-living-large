
namespace FCS_StorageSolutions.Configuration
{
    internal static class AuxPatchers
    {
        private const string ModKey = "ASS";

        

        private static string GetLanguage(string key)
        {
            return Language.main.Get(key);
        }

        internal static string OpenAlterraStorage()
        {
            return GetLanguage($"{ModKey}_OpenAlterraStorage");
        }

        public static string AlterraStorageDumpContainerTitle()
        {
            return GetLanguage($"{ModKey}_AlterraStorageDumpContainerTitle");
        }

        public static string TakeFormatted(string techType)
        {
            return string.Format(GetLanguage($"{ModKey}_TakeFormat"),techType);
        }

        public static string AlterraStorageAmountFormat(int count, int maxStorage)
        {
            return string.Format(GetLanguage($"{ModKey}_StorageAmountFormat"), count,maxStorage);
        }

        public static string ContainerNotEmpty()
        {
            return Language.main.Get("DeconstructNonEmptyStorageContainerError");
        }

        public static string OpenServerRack()
        {
            return GetLanguage($"{ModKey}_OpenServerRack");
        }

        public static string CloseServerRack()
        {
            return GetLanguage($"{ModKey}_CloseServerRack");
        }

        public static string AddItemToItemDisplay()
        {
            return GetLanguage($"{ModKey}_AddItemToItemDisplay");
        }

        public static string AddItemToItemDisplayDesc()
        {
            return GetLanguage($"{ModKey}_AddItemToItemDisplayDesc");
        }

        public static string NoItemToTake()
        {
            return GetLanguage($"{ModKey}_NoItemToTake");
        }

        public static string AddItemToNetwork()
        {
            return GetLanguage($"{ModKey}_AddItemToNetwork");
        }        
        
        public static string AddItemToNetworkDesc()
        {
            return GetLanguage($"{ModKey}_AddItemToNetworkDesc");
        }

        public static string Reset()
        {
            return GetLanguage($"{ModKey}_Reset");
        }
        
        public static string ItemDisplayResetDesc()
        {
            return GetLanguage($"{ModKey}_ItemDisplayResetDesc");
        }
        
        public static string RackCountFormat(int amount)
        {
            return string.Format(GetLanguage($"{ModKey}_RackCountFormat"),amount);
        }

        public static string ServerCountFormat(int amount)
        {
            return string.Format(GetLanguage($"{ModKey}_ServerCountFormat"),amount);
        }

        public static string TotalItemsFormat(int itemTotal,int serverTotal)
        {
            return string.Format(GetLanguage($"{ModKey}_TotalItemFormat"), itemTotal,serverTotal);
        }

        public static string TotalItemsFormat2(int itemTotal)
        {
            return string.Format(GetLanguage($"{ModKey}_TotalItemFormat2"), itemTotal);
        }

        public static string RenameDesc()
        {
            return GetLanguage($"{ModKey}_RenameDesc");
        }

        public static string Rename()
        {
            return GetLanguage($"{ModKey}_Rename");
        }

        public static string GlobalNetwork()
        {
            return GetLanguage($"{ModKey}_GlobalNetwork");
        }

        public static string GlobalNetworkDesc()
        {
            return GetLanguage($"{ModKey}_GlobalNetworkDesc");
        }

        public static string Multiplier()
        {
            return GetLanguage($"{ModKey}_Multiplier");
        }

        public static string MultiplierDesc()
        {
            return GetLanguage($"{ModKey}_MultiplierDesc");
        }
        
        public static string SearchForItemsMessage()
        {
            return GetLanguage($"{ModKey}_SearchItem");
        }

        public static string RackNotEmpty()
        {
            return GetLanguage($"{ModKey}_RackNotEmpty");
        }

        public static string AddServer()
        {
            return GetLanguage($"{ModKey}_AddServer");
        }

        public static string FormattingMachineAddServerDesc()
        {
            return GetLanguage($"{ModKey}_AddServerDesc");
        }

        public static string AddFilter()
        {
            return GetLanguage($"{ModKey}_AddFilter");
        }

        public static string AddFilterDesc()
        {
            return GetLanguage($"{ModKey}_AddFilterDesc");
        }

        public static string FilterItemNameFormat(string name)
        {
            return string.Format(GetLanguage($"{ModKey}_FilterItemName"), name);
        }        
        
        public static string FilterCategoryNameFormat(string name)
        {
            return string.Format(GetLanguage($"{ModKey}_FilterCategoryName"), name);
        }

        public static string MoonpoolSettings()
        {
            return GetLanguage($"{ModKey}_MoonpoolSettings");
        }        
        
        public static string AddToBlackList()
        {
            return GetLanguage($"{ModKey}_AddToBlackList");
        }

        public static string CraftFormatted(string name)
        {
            return string.Format(GetLanguage($"{ModKey}_CraftFormatted"),name);
        }

        public static string EnterAmount()
        {
            return GetLanguage($"{ModKey}_EnterAmount");
        }

        public static string AmountIsZero(string name)
        {
            return string.Format(GetLanguage($"{ModKey}_AmountIsZero"), name);
        }

        public static string CurrentBase()
        {
            return GetLanguage($"{ModKey}_CurrentBase");
        }
        
        public static string RemoteBase()
        {
            return GetLanguage($"{ModKey}_RemoteBase");
        }

        public static string IsFormatted()
        {
            return GetLanguage($"{ModKey}_IsFormatted");
        }

        public static string Filters()
        {
            return GetLanguage($"{ModKey}_Filters");
        }

        public static string PowerOnOff()
        {
            return GetLanguage($"{ModKey}_PowerButton");
        }

        public static string Submit()
        {
            return Language.main.Get("Submit");
        }

        public static string RenameAlterraStorage()
        {
            return GetLanguage($"{ModKey}_RenameRemoteStorage");
        }

        public static string OpenItemTransferUnit()
        {
            return GetLanguage($"{ModKey}_OpenItemTransferUnit");
        }

        public static string AllItemsNotAvailableToCraft()
        {
            return GetLanguage($"{ModKey}_AllItemsNotAvailableToCraft");
        }

        public static string PleaseSelectAnItemToCraft()
        {
            return GetLanguage($"{ModKey}_PleaseSelectAnItemToCraft");
        }

        public static string MaxTransceiverOperations()
        {
            return GetLanguage($"{ModKey}_MaxTransceiverOperations");
        }

        public static string DiskEjectButtonInformation()
        {
            return GetLanguage($"{ModKey}_DiskEjectButton");
        }
        public static string DiskConfigButtonInformation()
        {
            return GetLanguage($"{ModKey}_DiskConfigButton");
        }

        public static string TransceiversCantFilter()
        {
            return GetLanguage($"{ModKey}_TransceiversCantFilter");
        }
    }
}
