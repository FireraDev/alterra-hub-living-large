using System;
using System.Collections;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Crafting;
using Nautilus.Handlers;
using UnityEngine;
using UWE;

namespace FCS_AlterraHub.Buildables
{
    // Keeps the existing prefab factories and class IDs while registering them through Nautilus.
    public abstract class HubSpawnable
    {
        protected HubSpawnable(string classId, string friendlyName, string description)
        {
            ClassID = classId;
            FriendlyName = friendlyName;
            Description = description;
        }

        public string ClassID { get; }
        public string FriendlyName { get; }
        public string Description { get; }
        public TechType TechType { get; private set; }
        public string PrefabFileName { get; private set; }
        public virtual string AssetsFolder => null;
        public virtual WorldEntityInfo EntityInfo => null;
        protected virtual bool UnlockAtStart => false;
        protected event Action OnStartedPatching;
        protected event Action OnFinishedPatching;

        public virtual GameObject GetGameObject() => throw new NotSupportedException("This prefab uses asynchronous initialization.");

        public virtual IEnumerator GetGameObjectAsync(IOut<GameObject> result)
        {
            result.Set(GetGameObject());
            yield break;
        }

        protected virtual Sprite GetItemSprite() => null;

        protected virtual void ConfigurePrefab(CustomPrefab prefab)
        {
        }

        public void Patch()
        {
            OnStartedPatching?.Invoke();
            var info = PrefabInfo.WithTechType(ClassID, FriendlyName, Description, unlockAtStart: UnlockAtStart);
            TechType = info.TechType;
            PrefabFileName = info.PrefabFileName;

            Sprite icon = GetItemSprite();
            if (icon != null)
                info = info.WithIcon(icon);

            var prefab = new CustomPrefab(info);
            prefab.SetGameObject(GetGameObjectAsync);
            ConfigurePrefab(prefab);
            prefab.Register();

            WorldEntityInfo entityInfo = EntityInfo;
            if (entityInfo != null)
                WorldEntityDatabaseHandler.AddCustomInfo(ClassID, entityInfo);

            OnFinishedPatching?.Invoke();
        }
    }

    public abstract class HubBuildable : HubSpawnable
    {
        protected HubBuildable(string classId, string friendlyName, string description)
            : base(classId, friendlyName, description)
        {
        }

        public abstract TechGroup GroupForPDA { get; }
        public abstract TechCategory CategoryForPDA { get; }
        public virtual TechType RequiredForUnlock => TechType.None;
        public virtual bool UnlockedAtStart => true;
        public virtual string DiscoverMessage => null;
        protected override bool UnlockAtStart => UnlockedAtStart;
        protected abstract RecipeData GetBlueprintRecipe();

        protected override void ConfigurePrefab(CustomPrefab prefab)
        {
            prefab.SetRecipe(GetBlueprintRecipe());
            prefab.SetPdaGroupCategory(GroupForPDA, CategoryForPDA);
            if (RequiredForUnlock != TechType.None && RequiredForUnlock != TechType)
                prefab.SetUnlock(RequiredForUnlock);
        }
    }

    public abstract class HubCraftable : HubBuildable
    {
        protected HubCraftable(string classId, string friendlyName, string description)
            : base(classId, friendlyName, description)
        {
        }

        public virtual CraftTree.Type FabricatorType => CraftTree.Type.None;
        public virtual string[] StepsToFabricatorTab => Array.Empty<string>();

        protected override void ConfigurePrefab(CustomPrefab prefab)
        {
            if (FabricatorType == CraftTree.Type.None)
                prefab.SetRecipe(GetBlueprintRecipe());
            else
                prefab.SetRecipe(GetBlueprintRecipe()).WithFabricatorType(FabricatorType).WithStepsToFabricatorTab(StepsToFabricatorTab);

            prefab.SetPdaGroupCategory(GroupForPDA, CategoryForPDA);
            if (RequiredForUnlock != TechType.None && RequiredForUnlock != TechType)
                prefab.SetUnlock(RequiredForUnlock);
        }
    }

    public abstract class HubEquipable : HubCraftable
    {
        protected HubEquipable(string classId, string friendlyName, string description)
            : base(classId, friendlyName, description)
        {
        }

        public abstract EquipmentType EquipmentType { get; }
        public abstract QuickSlotType QuickSlotType { get; }
        public abstract Vector2int SizeInInventory { get; }

        protected override void ConfigurePrefab(CustomPrefab prefab)
        {
            base.ConfigurePrefab(prefab);
            prefab.SetEquipment(EquipmentType).WithQuickSlotType(QuickSlotType);
            CraftDataHandler.SetItemSize(TechType, SizeInInventory);
        }
    }
}
