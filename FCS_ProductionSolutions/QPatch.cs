using System.Collections.Generic;
using System.IO;
using System.Reflection;
using FCS_AlterraHub.Helpers;
using FCS_AlterraHub.Registration;
using FCS_HomeSolutions.Mods.Replicator.Buildables;
using FCS_ProductionSolutions.Buildable;
using FCS_ProductionSolutions.Configuration;
using FCS_ProductionSolutions.Mods.AutoCrafter.Buildable;
using FCS_ProductionSolutions.Mods.DeepDriller.Craftable;
using FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Buildable;
using FCS_ProductionSolutions.Mods.DeepDriller.HeavyDuty.Ores;
using FCS_ProductionSolutions.Mods.DeepDriller.LightDuty.Buildable;
using FCS_ProductionSolutions.Mods.DeepDriller.Managers;
using FCS_ProductionSolutions.Mods.HydroponicHarvester.Buildable;
using FCS_ProductionSolutions.Mods.MatterAnalyzer.Buildable;
using FCSCommon.Utilities;
using HarmonyLib;
using BepInEx;
using Nautilus.Handlers;
using Nautilus.Utility;

namespace FCS_ProductionSolutions
{
    [BepInPlugin(PluginId, PluginName, "1.0.1.117")]
    [BepInDependency(FCS_AlterraHub.QPatch.PluginId)]
    [BepInDependency("com.snmodding.nautilus")]
    public sealed class QPatch : BaseUnityPlugin
    {
        public const string PluginId = "com.productionsolutions.fcstudios";
        public const string PluginName = "FCS Production Solutions";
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
            FCSAlterraHubService.PublicAPI.OnPurge += Mod.Purge;
            ModelPrefab.Initialize();

            LanguageHandler.RegisterLocalizationFolder();
            
            //Harmony
            var harmony = new Harmony("com.productionsolutions.fcstudios");
            harmony.PatchAll(Assembly.GetExecutingAssembly());

            if (Configuration.IsHydroponicHarvesterEnabled)
            {
                var hydroHarvester = new HydroponicHarvesterPatch();
                hydroHarvester.Patch();
            }

            if (Configuration.IsReplicatorEnabled)
            {
                var replicator = new ReplicatorBuildable();
                replicator.Patch();
            }
            
            if (Configuration.IsReplicatorEnabled || Configuration.IsHydroponicHarvesterEnabled)
            {
                var matterAnalyzer = new MatterAnalyzerPatch();
                matterAnalyzer.Patch();
            }

            if (Configuration.IsDeepDrillerEnabled)
            {
                var sand = new SandSpawnable();
                sand.Patch();

                var glass = new FcsGlassCraftable();
                glass.Patch();

                var pingSprite = ImageUtils.LoadSpriteFromFile(Path.Combine(Mod.GetAssetFolder(), "DeepDriller_ping.png"));
                DeepDrillerPingType = WorldHelpers.CreatePingType("Deep Driller","Deep Driller",pingSprite);
                
                var deepDriller = new FCSDeepDrillerBuildable();
                deepDriller.Patch();

                var deepDrillerL = new DeepDrillerLightDutyBuildable();
                deepDrillerL.Patch();

                if (EnumHandler.ModdedEnumExists<TechType>("Cobalt"))
                {
                    QuickLogger.Info("Trying to Add ROTA Ores and Resources");
                    if(AddROTAOre("Cobalt", out var cobalt))
                    {
                        AddROTAOre("DrillableCobalt", out var ore, new List<TechType>(){ cobalt});
                    }

                    if (AddROTAOre("Emerald", out var emerald))
                    {
                        AddROTAOre("DrillableEmerald", out var ore, new List<TechType>() { emerald });
                    }

                    if (AddROTAOre("Morganite", out var morganite))
                    {
                        AddROTAOre("DrillableMorganite", out var ore, new List<TechType>() { morganite });
                    }

                    if (AddROTAOre("RedBeryl", out var redBeryl))
                    {
                        AddROTAOre("DrillableRedBeryl", out var ore,new List<TechType>() { redBeryl });

                    }

                    if (AddROTAOre("Sapphire", out var sapphire))
                    {
                        AddROTAOre("DrillableSapphire", out var ore, new List<TechType>() { sapphire });

                    }
                }
                else
                {
                    QuickLogger.Info("Return Of The Ancients was not Found");
                }
            }

            if (Configuration.IsAutocrafterEnabled)
            {
                var dssAutoCrafter = new AutoCrafterPatch();
                dssAutoCrafter.Patch();
            }

            //Register debug commands
            ConsoleCommandsHandler.RegisterConsoleCommands(typeof(DebugCommands));

            QuickLogger.Info($"Finished Patching");
        }

        private bool AddROTAOre(string oreName, out TechType techType, List<TechType> techTypes = null)
        {
            techType = TechType.None;
            if(EnumHandler.TryGetValue(oreName, out TechType ore))
            {
                if (techTypes != null&& !BiomeManager.AdditionalSpecialResources.ContainsKey(ore))
                {
                    BiomeManager.AdditionalSpecialResources.Add(ore,techTypes);
                }
                techType = ore;
                BiomeManager.Resources.Add(ore);
                QuickLogger.Info($"Added ROTA Ore/Resource {oreName}");
                return true;
            }

            return false;
        }

        public TechType Cobalt { get; set; }

        public static PingType DeepDrillerPingType { get; set; }
    }
}
