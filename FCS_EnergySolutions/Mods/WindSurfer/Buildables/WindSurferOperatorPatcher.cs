using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using FCS_AlterraHub.Buildables;
using FCS_AlterraHub.Enumerators;
using FCS_AlterraHub.Extensions;
using FCS_AlterraHub.Helpers;
using FCS_AlterraHub.Mods.Global.Spawnables;
using FCS_AlterraHub.Mono;
using FCS_AlterraHub.Registration;
using FCS_EnergySolutions.Buildable;
using FCS_EnergySolutions.Configuration;
using FCS_EnergySolutions.Mods.TelepowerPylon.Model;
using FCS_EnergySolutions.Mods.WindSurfer.Mono;
using FCSCommon.Utilities;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;
#if SUBNAUTICA
using Sprite = UnityEngine.Sprite;

#endif

namespace FCS_EnergySolutions.Mods.WindSurfer.Buildables
{
    internal partial class WindSurferOperatorBuildable : HubBuildable
    {
        private readonly GameObject _prefab;
        public override TechGroup GroupForPDA => TechGroup.Constructor;
        public override TechCategory CategoryForPDA => TechCategory.Constructor;
        public override TechType RequiredForUnlock => TechType.Constructor;
        public override bool UnlockedAtStart => false;

        protected override void ConfigurePrefab(CustomPrefab prefab)
        {
            prefab.SetRecipe(GetBlueprintRecipe())
                .WithFabricatorType(CraftTree.Type.Constructor)
                .WithStepsToFabricatorTab("FCSWindSurfer")
                .WithCraftingTime(20f);
            prefab.SetUnlock(RequiredForUnlock).WithPdaGroupCategory(GroupForPDA, CategoryForPDA);
        }


        private string _assetFolder => Mod.GetAssetFolder();
        public override string AssetsFolder => _assetFolder;

        public WindSurferOperatorBuildable() : base(Mod.WindSurferOperatorClassName, Mod.WindSurferOperatorFriendlyName, Mod.WindSurferOperatorDescription)
        {
            _prefab = ModelPrefab.GetPrefab(Mod.WindSurferOperatorPrefabName, true);

            OnStartedPatching += () =>
            {
                var WindSurferOperatorKit = new FCSKit(Mod.WindSurferOperatorKitClassID, Mod.WindSurferOperatorFriendlyName,
                    Path.Combine(AssetsFolder, $"{ClassID}.png"));
                WindSurferOperatorKit.Patch();
            };
            
            OnFinishedPatching += () =>
            {
                FCSAlterraHubService.PublicAPI.CreateStoreEntry(TechType, Mod.WindSurferOperatorKitClassID.ToTechType(), 1200000, StoreCategory.Energy);
            };
        }

        public override IEnumerator GetGameObjectAsync(IOut<GameObject> result)
        {
            var rocketRequest = CraftData.GetPrefabForTechTypeAsync(TechType.RocketBase);
            yield return rocketRequest;
            var rocketPlatform = rocketRequest.GetResult();
            var rocketEffects = rocketPlatform != null
                ? rocketPlatform.GetComponentInChildren<VFXConstructing>(true)
                : null;

            var prefab = GameObject.Instantiate(_prefab);
            prefab.SetActive(false);

            var center = new Vector3(0f, -0.7508821f, -0.01471424f);
            var size = new Vector3(21.9853f, 4.032976f, 21.93637f);
            GameObjectHelpers.AddConstructableBounds(prefab, size, center);

            var center1 = new Vector3(-0.04416943f, 3.445226f, -1.634275f);
            var size1 = new Vector3(10.03543f, 4.415778f, 5.564189f);
            GameObjectHelpers.AddConstructableBounds(prefab, size1, center1);

            var center2 = new Vector3(-0.5151188f, 1.820723f, 1.931715f);
            var size2 = new Vector3(5.648634f, 1.023046f, 1.70119f);
            GameObjectHelpers.AddConstructableBounds(prefab, size2, center2);

            var center3 = new Vector3(1.211275f, 0.902276f, 3.666859f);
            var size3 = new Vector3(2.013066f, 2.804552f, 2.079138f);
            GameObjectHelpers.AddConstructableBounds(prefab, size3, center3);

            prefab.EnsureComponent<TechTag>().type = TechType;
            prefab.EnsureComponent<PrefabIdentifier>().ClassId = ClassID;

            prefab.EnsureComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;

            var rigidbody = prefab.EnsureComponent<Rigidbody>();
            rigidbody.mass = 10000f;
            rigidbody.useGravity = false;
            rigidbody.isKinematic = true;

            // WorldForces pulls the platform down in air and pushes it back up below its draft.
            var worldForces = prefab.EnsureComponent<WorldForces>();
            worldForces.useRigidbody = rigidbody;
            worldForces.handleGravity = true;
            worldForces.handleDrag = true;
            worldForces.aboveWaterGravity = 20f;
            worldForces.underwaterGravity = -20f;
            worldForces.aboveWaterDrag = 0.15f;
            worldForces.underwaterDrag = 3f;
            worldForces.waterDepth = -5f;

            var beamPoints = prefab.EnsureComponent<BuildBotBeamPoints>();
            Transform points = prefab.transform.Find("Buildbot_BeamPoints")
                ?? GameObjectHelpers.FindGameObject(prefab, "Buildbot_BeamPoints")?.transform;
            if (points != null && points.childCount > 0)
            {
                beamPoints.beamPoints = new Transform[points.childCount];
                for (int i = 0; i < points.childCount; i++)
                    beamPoints.beamPoints[i] = points.GetChild(i);
            }
            else
            {
                beamPoints.beamPoints = new[] { prefab.transform };
            }

            Transform paths = GameObjectHelpers.FindGameObject(prefab, "BuildBotPaths")?.transform;
            if (paths != null)
            {
                foreach (Transform path in paths)
                    CreateBuildBotPath(prefab, path);
            }

            // Use the vanilla Mobile Vehicle Bay construction overlay and release callback.
            var constructing = prefab.EnsureComponent<VFXConstructing>();
            constructing.rBody = rigidbody;
            constructing.disableBehaviours = new List<Behaviour>();
            constructing.transparentShaders = rocketEffects?.transparentShaders ?? Array.Empty<Shader>();
            if (rocketEffects != null)
            {
                constructing.ghostMaterial = rocketEffects.ghostMaterial;
                constructing.alphaDetailTexture = rocketEffects.alphaDetailTexture;
                constructing.alphaTexture = rocketEffects.alphaTexture;
                constructing.surfaceSplashSound = rocketEffects.surfaceSplashSound;
                constructing.surfaceSplashFX = rocketEffects.surfaceSplashFX;
            }

            //Don't want it tipping over...
            var stabilizer = prefab.EnsureComponent<Stabilizer>();
            stabilizer.uprightAccelerationStiffness = 600f;

            //Add VFXSurfaces to adjust footstep sounds. This is technically not necessary for the interior colliders, however.
            foreach (Collider col in prefab.GetComponentsInChildren<Collider>(true))
            {
                var vfxSurface = col.gameObject.EnsureComponent<VFXSurface>();
                vfxSurface.surfaceType = VFXSurfaceTypes.metal;
            }

            MaterialHelpers.ChangeEmissionColor(AlterraHub.BaseDecalsEmissiveController, prefab, Color.cyan);
            MaterialHelpers.ChangeEmissionColor(AlterraHub.BaseSecondaryCol, prefab, Color.black);
            MaterialHelpers.ChangeEmissionStrength(AlterraHub.BaseLightsEmissiveController, prefab, 4f);

            var pc = prefab.AddComponent<PlatformController>();
            pc.Ports = new[]
            {
                GameObjectHelpers.FindGameObject(prefab, "Port_1"),
                GameObjectHelpers.FindGameObject(prefab, "Port_2"),
                GameObjectHelpers.FindGameObject(prefab, "Port_3"),
                GameObjectHelpers.FindGameObject(prefab, "Port_4"),
            };

            //The SubRoot component needs a lighting controller. Works nice too. A pain to setup in script.
            var lights = prefab.FindChild("LightsParent").AddComponent<LightingController>();
            lights.lights = new MultiStatesLight[0];
            foreach (Transform child in lights.transform)
            {
                var newLight = new MultiStatesLight();
                newLight.light = child.GetComponent<Light>();
                newLight.intensities =
                    new[]
                    {
                        1f, 0.5f, 0f
                    }; //Full power: intensity 1. Emergency : intensity 0.5. No power: intensity 0.
                lights.RegisterLight(newLight);
            }


            //Necessary for SubRoot class Update behaviour so it doesn't return an error every frame.
            prefab.EnsureComponent<BehaviourLOD>();

            var sr = prefab.AddComponent<WindSurferOperatorSubroot>();

            var pr = prefab.AddComponent<BasePowerRelay>();
            pr.maxOutboundDistance = 0;
            pr.subRoot = sr;
            // The relay initializes a preview even though the Operator cannot build vanilla power links.
            var powerPreview = new GameObject("PowerRelayPreview");
            powerPreview.transform.SetParent(prefab.transform, false);
            powerPreview.SetActive(false);
            pr.powerSystemPreviewPrefab = powerPreview;

            UWEHelpers.CreateStorageContainer(prefab.FindChild("InternalStorage"), prefab.FindChild("StorageRoot"), ClassID, "Storage Locker", 6, 8);

            prefab.AddComponent<WindSurferOperatorController>();

            MaterialHelpers.ApplyGlassShaderTemplate(prefab, "_glass", Mod.ModPackID);
            MaterialHelpers.ChangeEmissionStrength(AlterraHub.BaseBeaconLightEmissiveController, prefab, 6);
            result.Set(prefab);
        }


        protected override RecipeData GetBlueprintRecipe()
        {
            QuickLogger.Debug($"Creating recipe...");
            // Create and associate recipe to the new TechType
            var customFabRecipe = new RecipeData()
            {
                craftAmount = 1,
                Ingredients = new List<Ingredient>()
                {
                    new Ingredient(Mod.WindSurferOperatorKitClassID.ToTechType(),1)
                }
            };
            return customFabRecipe;
        }

        protected override Sprite GetItemSprite()
        {
            return ImageUtils.LoadSpriteFromFile(Path.Combine(_assetFolder, $"{ClassID}.png"));
        }

        private static void CreateBuildBotPath(GameObject gameobjectWithComponent, Transform parent)
        {
            var comp = gameobjectWithComponent.AddComponent<BuildBotPath>();
            comp.points = new Transform[parent.childCount];
            for (int i = 0; i < parent.childCount; i++)
            {
                comp.points[i] = parent.GetChild(i);
            }
        }
    }

    internal class WindSurferOperatorSubroot : SubRoot
    {
        public override void Awake()
        {
            var interior = gameObject.FindChild("InteriorTrigger");
            if (interior != null)
                interior.EnsureComponent<InteriorTrigger>();
            this.LOD = GetComponent<BehaviourLOD>();
            this.rb = GetComponent<Rigidbody>();
            this.worldForces = GetComponent<WorldForces>();
            this.isBase = true;
            this.lightControl = GetComponentInChildren<LightingController>();
            this.modulesRoot = gameObject.transform;
            this.powerRelay = GetComponent<BasePowerRelay>();
            BaseManager.FindManager(this);

            if (QPatch.Configuration.IsTelepowerPylonEnabled)
            {
                var baseTPowerManager = gameObject.EnsureComponent<BaseTelepowerPylonManager>();
                baseTPowerManager.SubRoot = this;
                BaseTelepowerPylonManager.RegisterPylonManager(baseTPowerManager);
            }
        }

        private void OnDestroy()
        {
            if (QPatch.Configuration.IsTelepowerPylonEnabled)
            {
                var baseTPowerManager = gameObject.GetComponent<BaseTelepowerPylonManager>();
                BaseTelepowerPylonManager.UnRegisterPylonManager(baseTPowerManager);
            }
        }
    }

    internal class InteriorTrigger : MonoBehaviour
    {
        private SubRoot _subRoot;
        private BoxCollider _volume;

        private void Awake()
        {
            _subRoot = GetComponentInParent<SubRoot>();
            _volume = GetComponent<BoxCollider>();
            if (_volume == null)
                return;

            // The bundle marks the floor with a shallow trigger. Include the occupied room above it.
            var roomHeightAboveTrigger = Vector3.up * (2.3f / _volume.transform.TransformVector(Vector3.up).magnitude);
            _volume.center += roomHeightAboveTrigger * .5f;
            _volume.size += roomHeightAboveTrigger;
        }

        private void FixedUpdate()
        {
            var player = Player.main;
            if (player == null || _subRoot == null || _volume == null)
                return;

            var currentSub = player.GetCurrentSub();
            if (currentSub != null && currentSub != _subRoot)
                return;

            // The active player collider changes with the movement mode and can be disabled during Unstuck.
            var center = player.playerController.GetPlayerCenterPosition();
            bool inside = _volume.enabled && _volume.bounds.Contains(center) &&
                (_volume.ClosestPoint(center) - center).sqrMagnitude < .0001f;

            if (currentSub == _subRoot)
            {
                if (!inside)
                    player.SetCurrentSub(null);
            }
            else if (inside && player.GetVehicle() == null && player.currentEscapePod == null)
            {
                player.SetCurrentSub(_subRoot);
            }
        }

        private void OnDisable()
        {
            var player = Player.main;
            if (player != null && _subRoot != null && player.GetCurrentSub() == _subRoot)
                player.SetCurrentSub(null);
        }
    }
}
