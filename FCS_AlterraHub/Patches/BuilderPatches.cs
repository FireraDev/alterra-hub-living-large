using FCS_AlterraHub.Systems;
using HarmonyLib;

namespace FCS_AlterraHub.Patches
{
    [HarmonyPatch(typeof(EndCreditsManager), nameof(EndCreditsManager.OnLateUpdate))]
    internal static class EndCreditsDebtVoicePatch
    {
        [HarmonyPrefix]
        private static void Prefix(EndCreditsManager __instance, out EndCreditsManager.Phase __state)
        {
            __state = __instance.phase;
        }

        [HarmonyPostfix]
        private static void Postfix(EndCreditsManager __instance, EndCreditsManager.Phase __state)
        {
            if (__instance.phase != EndCreditsManager.Phase.Credits || __state == __instance.phase)
                return;

            var account = CardSystem.main;
            if (account == null || DayNightCycle.main == null || VoiceNotificationSystem.main == null)
                return;

            if (account.IsDebitPaid())
                VoiceNotificationSystem.main.Play("Play_DebtPaid_key");
            else if (account.HasPaymentBeenMadeToDebit())
                VoiceNotificationSystem.main.Play("Play_NotDebtPaid_key");
        }
    }
}
