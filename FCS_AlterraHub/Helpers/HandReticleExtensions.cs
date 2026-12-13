global using FCS_AlterraHub.Helpers;

namespace FCS_AlterraHub.Helpers
{
    public static class HandReticleExtensions
    {
        public static void SetInteractText(this HandReticle reticle, string primary, string secondary = "",
            bool primaryTranslate = true, bool secondaryTranslate = true, bool showBinding = false)
        {
            reticle.SetText(HandReticle.TextType.Hand, primary, primaryTranslate);
            reticle.SetText(HandReticle.TextType.HandSubscript, secondary, secondaryTranslate,
                showBinding ? GameInput.Button.LeftHand : GameInput.Button.None);
        }

        public static void SetInteractTextRaw(this HandReticle reticle, string primary, string secondary)
        {
            reticle.SetTextRaw(HandReticle.TextType.Hand, primary);
            reticle.SetTextRaw(HandReticle.TextType.HandSubscript, secondary);
        }

        public static void SetUseTextRaw(this HandReticle reticle, string primary, string secondary)
        {
            reticle.SetTextRaw(HandReticle.TextType.Use, primary);
            reticle.SetTextRaw(HandReticle.TextType.UseSubscript, secondary);
        }
    }
}
