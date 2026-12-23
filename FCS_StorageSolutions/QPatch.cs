using System.IO;
using System.Reflection;
using BepInEx;
using FCS_AlterraHub.API;
using FCS_AlterraHub.Buildables;
using FCS_AlterraHub.Registration;
using FCS_StorageSolutions.Configuration;
using FCS_StorageSolutions.Mods.AlterraStorage.Buildable;
using FCS_StorageSolutions.Mods.AlterraStorage.Mono;
using FCS_StorageSolutions.Mods.DataStorageSolutions.Buildable;
using FCS_StorageSolutions.Mods.DataStorageSolutions.Spawnable;
using DataStorageSolutions.Patches;
using FCSCommon.Utilities;
using HarmonyLib;
using Nautilus.Handlers;
using UnityEngine;

namespace FCS_StorageSolutions
{
    [BepInPlugin(PluginId, PluginName, "1.0.1.26")]
    [BepInDependency(FCS_AlterraHub.QPatch.PluginId)]
    [BepInDependency("com.snmodding.nautilus")]
    public sealed class QPatch : BaseUnityPlugin
    {
        public const string PluginId = "com.storagesolutions.fcstudios";
        public const string PluginName = "FCS Storage Solutions";
        internal static Config Configuration { get; private set; }

        private void Awake()
        {
            if (!FCS_AlterraHub.QPatch.IsReady)
            {
                Logger.LogError("Storage Solutions requires an initialized Alterra Hub.");
                return;
            }

            Configuration = OptionsPanelHandler.RegisterModOptions<Config>();
            if (!Configuration.IsRemoteStorageEnabled && !Configuration.IsDataStorageSolutionsEnabled)
                return;

            QuickLogger.ModName = PluginName;
            QuickLogger.DebugLogsEnabled = Configuration.EnableDebugLogs;
            var bundle = FCSAssetBundlesService.PublicAPI.GetAssetBundleByName(Mod.ModBundleName, Mod.GetModDirectory());
            if (bundle == null)
            {
                Logger.LogError($"Remote Storage assets could not be loaded from {Path.Combine(Mod.GetAssetPath(), Mod.ModBundleName)}.");
                return;
            }

            var hub = FCSAlterraHubService.PublicAPI;
            hub.RegisterModPack(Mod.ModPackID, Mod.ModBundleName, Assembly.GetExecutingAssembly());
            LanguageHandler.RegisterLocalizationFolder();

            if (Configuration.IsRemoteStorageEnabled && AlterraHub.LoadPrefabAssetV2(Mod.AlterraStorageClassName, bundle, out GameObject model))
            {
                new AlterraStoragePatch(model).Patch();
                Logger.LogInfo("Remote Storage Unit registered.");
            }

            var harmony = new Harmony(PluginId);
            if (Configuration.IsDataStorageSolutionsEnabled)
            {
                ModelPrefab.ModBundle = bundle;
                ModelPrefab.Initialize();
                new DSSServerSpawnable().Patch();
                new DSSItemDisplayPatch().Patch();
                new DSSTerminalPatch().Patch();
                new DSSAntennaPatch().Patch();
                new DSSWallServerRackPatch().Patch();
                new DSSFloorServerRackPatch().Patch();
                new DSSTransceiver().Patch();

                var tooltip = AccessTools.Method(typeof(TooltipFactory), nameof(TooltipFactory.InventoryItem));
                if (tooltip != null)
                    harmony.Patch(tooltip, postfix: new HarmonyMethod(typeof(TooltipFactory_Patch), nameof(TooltipFactory_Patch.GetToolTip)));
                hub.RegisterEncyclopediaEntry(Mod.ModPackID);
                Logger.LogInfo("Data Storage Solutions registered.");
            }
            else
            {
                hub.RegisterEncyclopediaEntry(Mod.ModPackID, "Storage__Remote Storage Unit");
            }

            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
    }

    [HarmonyPatch(typeof(StorageContainer), nameof(StorageContainer.OnProtoSerializeObjectTree))]
    internal static class RemoteStorageSavePatch
    {
        private static void Prefix(StorageContainer __instance)
        {
            if (__instance.TryGetComponent<AlterraStorageController>(out var remoteStorage))
                remoteStorage.FlushPendingItems();
        }
    }
}
