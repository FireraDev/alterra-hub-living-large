
namespace FCS_LifeSupportSolutions.Configuration
{
    internal static class AuxPatchers
    {
        private const string ModKey = "ALS";



        private static string GetLanguage(string key)
        {
            return Language.main.Get(key);
        }

        public static string Clear()
        {
            return GetLanguage($"{ModKey}_Clear");
        }

        public static string Purchase()
        {
            return GetLanguage($"{ModKey}_Purchase");
        }

        public static string CostFormat(decimal amount)
        {
            return string.Format(GetLanguage($"{ModKey}_Cost"),amount);
        }

        public static string NoInventorySpace()
        {
            return Language.main.Get("InventoryFull");
        }

        public static string InvalidItem()
        {
            return GetLanguage($"{ModKey}_InvalidItem");
        }

        public static string NoCard()
        {
            return GetLanguage($"{ModKey}_NoDebitCard");
        }

        public static string NotEnoughCredit()
        {
            return GetLanguage($"{ModKey}_NotEnoughCredit");
        }

        public static string TakeMedKit()
        {
            return Language.main.Get("MedicalCabinet_PickupMedKit");
        }

        public static string NoMedKitsToTake()
        {
            return GetLanguage($"{ModKey}_NoMedKitsToTake");
        }

        public static string HealPlayer()
        {
            return GetLanguage($"{ModKey}_HealPlayer");
        }

        public static string TakeOxygen()
        {
            return GetLanguage($"{ModKey}_TakeOxygen");
        }

        public static string TakeOxygenDesc()
        {
            return GetLanguage($"{ModKey}_TakeOxygenDesc");
        }

        public static string OxygenTankHasAttachment()
        {
            return GetLanguage($"{ModKey}_HasPipeAttachment");
        }
    }
}
