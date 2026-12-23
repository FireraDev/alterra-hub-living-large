using System.IO;
using FCSCommon.Utilities;
using System.Reflection;
using FCS_AlterraHub.Registration;
using FCS_LifeSupportSolutions.Buildable;
using FCS_LifeSupportSolutions.Configuration;
using FCS_LifeSupportSolutions.Mods.BaseOxygenTank.Buildable;
using FCS_LifeSupportSolutions.Mods.BaseUtilityUnit.Buildable;
using FCS_LifeSupportSolutions.Mods.EnergyPillVendingMachine.Buildable;
using FCS_LifeSupportSolutions.Mods.MiniMedBay.Buildable;
using FCS_LifeSupportSolutions.Spawnables;
using HarmonyLib;
using BepInEx;
using Nautilus.Handlers;

namespace FCS_LifeSupportSolutions
{

    /*
     * If you are trying to build the project after changing it for subnautica check the build settings
     * make sure all build settings line up with the correct engine.
     */

    [BepInPlugin(PluginId, PluginName, "1.0.1.13")]
    [BepInDependency(FCS_AlterraHub.QPatch.PluginId)]
    [BepInDependency("com.snmodding.nautilus")]
    public sealed class QPatch : BaseUnityPlugin
    {
        public static bool IsRefillableOxygenTanksInstalled { get; } =
            EnumHandler.ModdedEnumExists<TechType>("HighCapacityTankRefill");
        internal string Version { get; private set; } 
        public const string PluginId = "com.lifesupportsolutions.fcstudios";
        public const string PluginName = "FCS Life Support Solutions";
        internal static Config Configuration { get; private set; }

        private void Awake()
        {
            if (!FCS_AlterraHub.QPatch.IsReady)
            {
                Logger.LogError($"{PluginName} requires an initialized Alterra Hub.");
                return;
            }

            string bundle = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets", Mod.ModBundleName);
            if (!File.Exists(bundle))
            {
                Logger.LogError($"Missing official asset bundle: {bundle}");
                return;
            }

            QuickLogger.ModName = PluginName;
            Configuration = OptionsPanelHandler.RegisterModOptions<Config>();

            FCSAlterraHubService.PublicAPI.RegisterModPack(Mod.ModPackID, Mod.ModBundleName, Assembly.GetExecutingAssembly());
            FCSAlterraHubService.PublicAPI.RegisterEncyclopediaEntry(Mod.ModPackID);

            LanguageHandler.RegisterLocalizationFolder();
            ModelPrefab.Initialize();

            if (Configuration.IsEnergyPillVendingMachineEnabled)
            {
                var energyPillVendingMachine = new EnergyPillVendingMachinePatcher();
                energyPillVendingMachine.Patch();

                var redEnergyPill = new PillPatch("RedEnergyPill", "Red Adrenaline Pill",
                    "The red adrenaline pill refills your adrenaline bar to give you a 2 minute boost, returning your speed to normal when you are extremely hungry or thirsty.",
                    ModelPrefab.RedEnergyPillPrefab);
                redEnergyPill.Patch();
                Mod.RedEnergyPillTechType = redEnergyPill.TechType;

                var greenEnergyPill = new PillPatch("GreenEnergyPill", "Green Adrenaline Pill",
                    "The green adrenaline pill refills your adrenaline bar to give you a 1 minute boost, returning your speed to normal when you are extremely hungry or thirsty.",
                    ModelPrefab.GreenEnergyPillPrefab);
                greenEnergyPill.Patch();
                Mod.GreenEnergyPillTechType = greenEnergyPill.TechType;

                var blueEnergyPill = new PillPatch("BlueEnergyPill", "Blue Adrenaline Pill",
                    "The blue adrenaline pill refills your adrenaline bar to give you a 30 second boost, returning your speed to normal when you are extremely hungry or thirsty.",
                    ModelPrefab.BlueEnergyPillPrefab);
                blueEnergyPill.Patch();
                Mod.BlueEnergyPillTechType = blueEnergyPill.TechType;
            }

            if (Configuration.IsMiniMedBayEnabled)
            {
                var miniMedBay = new MiniMedBayPatcher();
                miniMedBay.Patch();
            }

            if (Configuration.BaseUtilityUnitIsModEnabled)
            {
                var baseUtilityUnit = new BaseUtilityUnitPatch();
                baseUtilityUnit.Patch();
                var baseOxygenTankPatchKit = new BaseOxygenTankPatch($"{Mod.BaseOxygenTankClassID}KitType", $"{Mod.BaseOxygenTankClassID}KitType", true);
                baseOxygenTankPatchKit.Patch();                
                
                var baseOxygenTankPatchResources = new BaseOxygenTankPatch(Mod.BaseOxygenTankClassID, Mod.BaseOxygenTankClassID);
                baseOxygenTankPatchResources.Patch();
            }
            
            //Register debug commands
            ConsoleCommandsHandler.RegisterConsoleCommands(typeof(DebugCommands));

            var harmony = new Harmony("com.lifesupportsolutions.fstudios");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
    }
}