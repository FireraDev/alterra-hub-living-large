using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FCS_AlterraHub.Buildables;
using FCS_AlterraHub.Configuration;
using FCS_AlterraHub.DataCollectors;
using FCS_AlterraHub.Helpers;
using FCS_AlterraHub.Mods.FCSPDA.Enums;
using FCS_AlterraHub.Mods.FCSPDA.Mono;
using FCS_AlterraHub.Mono;
using FCS_AlterraHub.Registration;
using FCS_AlterraHub.Structs;
using FCS_AlterraHub.Systems;
using FCSCommon.Utilities;
using HarmonyLib;
using UnityEngine;
using UWE;


namespace FCS_AlterraHub.Patches
{
    [HarmonyPatch]
    public static class Player_Patches
    {
        internal static Action OnPlayerUpdate;
        internal static bool ForceOpenPDA { get; set; }
        internal static FCSPDAController FCSPDA;
        private static bool _wasPlaying;
        private static bool _firstMissionAdded;
        private static float _time;
        public static Transform SunTarget { get; private set; }

        [HarmonyPatch(typeof(Player), nameof(Player.Awake))]
        [HarmonyPostfix]
        private static void Awake_Postfix(Player __instance)
        {
            
            __instance.gameObject.EnsureComponent<VoiceNotificationSystem>();
            __instance.gameObject.EnsureComponent<CreditNotificationSystem>();
            var f = uSkyManager.main?.SunLight?.transform;
            if (f != null)
            {
                QuickLogger.Debug("Found Directional Light");
                var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                go.transform.SetParent(f.transform, false);
                Utils.ZeroTransform(go.transform);
                go.transform.localPosition = new Vector3(0, 0, -50000);
                SunTarget = go.transform;
            }

            QuickLogger.Debug("Player Awake",true);


            CoroutineHost.StartCoroutine(CreateFcsPda(__instance));
            PatreonCollector.GetData();
            //var shouldPlay = (bool)_shouldPlayIntro.GetValue(__instance.GetPDA());



            //Mod.OnGamePlaySettingsLoaded += settings =>
            //{
            //    CoroutineHost.StartCoroutine(Mod.SpawnAlterraFabStation(settings));
            //};
            Mod.LoadGamePlaySettings();
        }
        
        
        [HarmonyPatch(typeof(Player), nameof(Player.Update))]
        [HarmonyPostfix]
        private static void Update_Postfix(Player __instance)
        {
            OnPlayerUpdate?.Invoke();
            if (FCSPDA != null)
            {
                FCSPDA.AudioTrack.isPlaying(out bool isPlaying);
                
                if (isPlaying && WorldHelpers.CheckIfPaused())
                {
                    FCSPDA.AudioTrack.setPaused(true);
                    _wasPlaying = true;
                }

                if (_wasPlaying && !WorldHelpers.CheckIfPaused())
                {
                    FCSPDA.AudioTrack.setPaused(false);
                    FCSPDA.AudioTrack.setVolume(SoundSystem.voiceVolume);
                    _wasPlaying = false;
                }
            }


            if (FCSPDA != null)
            {
                bool togglePda = Input.GetKeyDown(QPatch.Configuration.FCSPDAKeyCode);
                if (togglePda && FCSPDA.IsOpen)
                {
                    FCSPDA.Close();
                }
                else if (!FCSPDA.IsOpen && (togglePda || ForceOpenPDA) && !__instance.GetPDA().isOpen)
                {
                    if (Input.GetKey(KeyCode.RightControl) || Input.GetKey(KeyCode.LeftControl))
                        FCSPDA.GoToPage(PDAPages.Teleportation);

                    FCSPDA.Open();
                }

                ForceOpenPDA = false;
            }

            _time += Time.deltaTime;

            if (_time >= 1)
            {
                BaseManager.RemoveDestroyedBases();
            }
        }

        [HarmonyPatch(typeof(Player), nameof(Player.OnProtoSerialize))]
        [HarmonyPostfix]
        private static void OnProtoSerialize_Postfix()
        {
            if (FCSPDA == null)
                return;

            try
            {
                Mod.Save();
            }
            catch (Exception error)
            {
                QuickLogger.Error($"Alterra Hub save failed: {error}");
            }
        }
        
        private static IEnumerator CreateFcsPda(Player player)
        {
            yield return new WaitUntil(() => player == null || player.GetPDA()?.screenAnchor != null);
            if (player == null)
                yield break;

            var vanillaPda = player.GetPDA();
            Transform hand = vanillaPda.transform.parent;
            var model = GameObject.Instantiate(AlterraHub.FcsPDAPrefab, hand, false);
            model.transform.localPosition = vanillaPda.transform.localPosition;
            model.transform.localRotation = vanillaPda.transform.localRotation;

            var vanillaRenderer = vanillaPda.GetComponentInChildren<Renderer>(true);
            int viewModelLayer = vanillaRenderer != null ? vanillaRenderer.gameObject.layer : vanillaPda.gameObject.layer;
            foreach (Renderer renderer in model.GetComponentsInChildren<Renderer>(true))
                renderer.gameObject.layer = viewModelLayer;

            var canvas = model.GetComponentInChildren<Canvas>();
            if (canvas != null)
                canvas.sortingLayerID = 1479780821;

            var rigidbody = model.EnsureComponent<Rigidbody>();
            rigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
            rigidbody.isKinematic = true;
            MaterialHelpers.ApplyGlassShaderTemplate(model, "_glass", Mod.ModPackID);

            var controller = model.AddComponent<FCSPDAController>();
            FCSPDA = controller;
            controller.SetInstance(vanillaPda);
            controller.LoadFromSave(Mod.GetAlterraHubSaveData());
            AddUnlockedEncyclopediaEntries(FCSAlterraHubService.InternalAPI.EncyclopediaEntries);
            model.SetActive(false);
        }

        private static void AddUnlockedEncyclopediaEntries(List<Dictionary<string, List<EncyclopediaEntryData>>> encyclopediaEntries)
        {
            foreach (var data in from entry in encyclopediaEntries from data in entry from entryData in data.Value where entryData.Unlocked select data)
            {
#if SUBNAUTICA
                PDAEncyclopedia.Add(data.Key, false);
#endif
            }
        }
    }
}
