using System.Collections.Generic;
using FCSCommon.Utilities;
using Nautilus.Crafting;
using Nautilus.Handlers;
#if SUBNAUTICA

#endif
namespace FCS_ProductionSolutions.Mods.AutoCrafter.Helpers
{
    public static class CrafterLogicHelper
    {
        public static List<TechType> BlackList = new List<TechType>() { TechType.Titanium, TechType.Copper };

        public static bool IsItemUnlocked(TechType techType, bool useDefault = false)
        {
#if DEBUG
            QuickLogger.Debug($"Checking if {Language.main.Get(techType)} is unlocked");
#endif
            if (useDefault)
            {
                return CrafterLogic.IsCraftRecipeUnlocked(techType);
            }


            if (GameModeUtils.RequiresBlueprints())
            {
                RecipeData data = GetData(techType);
                if (data != null && !BlackList.Contains(techType))
                {
                    foreach (Ingredient ingredient in data.Ingredients)
                    {
                        if (!CrafterLogic.IsCraftRecipeUnlocked(ingredient.techType))
                            return false;
                    }
                }
            }

#if DEBUG
            QuickLogger.Debug($"{Language.main.Get(techType)} is unlocked");
#endif
            return true;
        }

        internal static RecipeData GetData(TechType techType)
        {
            return CraftDataHandler.GetRecipeData(techType);
        }

        public static void Inc<T>(this Dictionary<T, int> dictionary, T key, int value = 1)
        {
            int num;
            dictionary.TryGetValue(key, out num);
            dictionary[key] = num + value;
        }
    }
}

