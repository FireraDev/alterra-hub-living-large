using System;
using System.IO;
using FCS_AlterraHub.Enumerators;
using FCS_AlterraHub.Helpers;
using FCS_AlterraHub.Mods.Global.Spawnables;
using FCS_AlterraHub.Registration;
using FCS_StorageSolutions.Configuration;
using FCS_StorageSolutions.Mods.AlterraStorage.Mono;
using FCSCommon.Utilities;
using Nautilus.Crafting;
using FCS_AlterraHub.Buildables;
using Nautilus.Utility;
using UnityEngine;


namespace FCS_StorageSolutions.Mods.AlterraStorage.Buildable
{
    internal class AlterraStoragePatch : HubBuildable
    {
        public override TechGroup GroupForPDA => TechGroup.Miscellaneous;
        public override TechCategory CategoryForPDA => TechCategory.Misc;
        public override string AssetsFolder => Mod.GetAssetPath();
        private readonly GameObject _model;
        private TechType kitTechType = TechType.None;

        public AlterraStoragePatch(GameObject model) : base(Mod.AlterraStorageClassName, Mod.AlterraStorageFriendlyName, Mod.AlterraStorageDescription)
        {
            _model = model;
            OnStartedPatching += () =>
            {
                var AlterraStorageKit = new FCSKit(Mod.AlterraStorageKitClassID, Mod.AlterraStorageFriendlyName, Path.Combine(AssetsFolder, $"{ClassID}.png"));
                AlterraStorageKit.Patch();
                kitTechType = AlterraStorageKit.TechType;
            };

            OnFinishedPatching += () =>
            {
                FCSAlterraHubService.PublicAPI.CreateStoreEntry(TechType, kitTechType, 94500, StoreCategory.Storage);
            };
        }

        public override GameObject GetGameObject()
        {
            try
            {
                var prefab = GameObject.Instantiate(_model);
                prefab.SetActive(false);

                var size = new Vector3(1.353966f, 2.503282f, 1.006555f);
                var center = new Vector3(0.006554961f, 1.394679f, 0.003277525f);

                GameObjectHelpers.AddConstructableBounds(prefab, size, center);

                var model = prefab.FindChild("model");

                //========== Allows the building animation and material colors ==========// 
                Renderer[] renderers = prefab.GetComponentsInChildren<Renderer>(true);
                SkyApplier skyApplier = prefab.EnsureComponent<SkyApplier>();
                skyApplier.renderers = renderers;
                skyApplier.anchorSky = Skies.Auto;
                //========== Allows the building animation and material colors ==========// 

                // Add constructible
                var constructable = prefab.EnsureComponent<Constructable>();

                constructable.allowedOutside = true;
                constructable.allowedInBase = true;
                constructable.allowedOnGround = true;
                constructable.allowedOnWall = false;
                constructable.rotationEnabled = true;
                constructable.allowedOnCeiling = false;
                constructable.allowedInSub = true;
                constructable.allowedOnConstructables = true;
                constructable.model = model;
                constructable.techType = TechType;

                prefab.EnsureComponent<PrefabIdentifier>().ClassId = ClassID;

                var lw = prefab.EnsureComponent<LargeWorldEntity>();
                lw.cellLevel = LargeWorldEntity.CellLevel.Global;

                prefab.EnsureComponent<TechTag>().type = TechType;

                var storage = prefab.EnsureComponent<StorageContainer>();
                storage.prefabRoot = prefab;
                storage.width = 1;
                storage.height = 1;
                storage.storageLabel = "Alterra Storage";
                storage.preventDeconstructionIfNotEmpty = true;
                var storageRoot = prefab.FindChild("StorageRoot");
                if (storageRoot == null)
                {
                    storageRoot = new GameObject("StorageRoot");
                    storageRoot.transform.SetParent(prefab.transform, false);
                }
                storage.storageRoot = storageRoot.EnsureComponent<ChildObjectIdentifier>();
                storage.storageRoot.classId = ClassID;

                prefab.AddComponent<AlterraStorageController>();

                return prefab;

            }
            catch (Exception e)
            {
                QuickLogger.Error(e.ToString());
            }

            return null;
        }

        protected override RecipeData GetBlueprintRecipe()
        {
            return new RecipeData(new Ingredient(kitTechType, 1));
        }

        protected override Sprite GetItemSprite()
        {
            return ImageUtils.LoadSpriteFromFile(Path.Combine(AssetsFolder, $"{ClassID}.png"));
        }
    }
}
