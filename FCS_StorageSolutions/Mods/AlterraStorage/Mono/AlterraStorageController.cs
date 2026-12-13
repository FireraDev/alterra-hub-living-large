using System;
using System.Collections.Generic;
using System.Linq;
using FCS_AlterraHub.Buildables;
using FCS_AlterraHub.Enumerators;
using FCS_AlterraHub.Helpers;
using FCS_AlterraHub.Interfaces;
using FCS_AlterraHub.Model;
using FCS_AlterraHub.Mono;
using FCS_AlterraHub.Mono.Controllers;
using FCS_AlterraHub.Registration;
using FCS_StorageSolutions.Configuration;
using FCSCommon.Helpers;
using FCSCommon.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace FCS_StorageSolutions.Mods.AlterraStorage.Mono
{
    internal class AlterraStorageController : FcsDevice, IHandTarget, IFCSDisplay,IFCSStorage
    {
        private bool _isFromSave;
        private bool _registered;
        private DumpContainer _dumpContainer;
        private StorageContainer _storageContainer;
        private GridHelperV2 _inventoryGrid;
        private bool _isBeingDestroyed;
        private InterfaceInteraction _interactionHelper;
        private Text _storageAmount;
        private const int MAXSTORAGE = 200;

        public override bool IsVisible => true;
        public override bool DoesTakePower { get; set; } = false;
        public override bool IsOperational => IsConstructed && IsInitialized;
        public Action<int, int> OnContainerUpdate { get; set; }
        public Action<FcsDevice, TechType> OnContainerAddItem { get; set; }
        public Action<FcsDevice, TechType> OnContainerRemoveItem { get; set; }

        public int GetContainerFreeSpace => Math.Max(0, MAXSTORAGE - StorageCount()); 
        public bool IsFull => GetContainerFreeSpace == 0;
        private readonly List<InventoryButton> _inventoryButtons = new();
        private NameController _nameController;
        private Text _labelText;
        private PaginatorController _paginatorController;
        private bool _subscribed;

        public override StorageType StorageType => StorageType.RemoteStorage;

        #region Unity Methods

        private void Start()
        {
            OnConstructedChanged(IsConstructed || (GetComponent<Constructable>()?.constructed ?? false));
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            _isBeingDestroyed = true;
            if (_storageContainer?.container != null)
            {
                _storageContainer.container.onAddItem -= OnStorageUpdate;
                _storageContainer.container.onRemoveItem -= OnStorageUpdate;
            }
        }

        #endregion

        public override Vector3 GetPosition()
        {
            return transform.position;
        }

        public override IFCSStorage GetStorage()
        {
            return this;
        }

        private void LateUpdate()
        {
            if (!IsConstructed)
                return;

            if (!IsInitialized)
                Initialize();

            string id = GetPrefabID();
            if (string.IsNullOrEmpty(id))
                return;

            if (!_registered)
            {
                FCSAlterraHubService.PublicAPI.RegisterDevice(this, Mod.AlterraStorageTabID, Mod.ModPackID);
                Manager?.AlertNewFcsStoragePlaced(this);
                _registered = true;
            }

            if (_isFromSave)
            {
                _isFromSave = false;
                var data = Mod.GetAlterraStorageSaveData(id);
                if (data.ColorTemplate != null)
                    _colorManager.LoadTemplate(data.ColorTemplate.Value);
                if (!string.IsNullOrWhiteSpace(data.StorageName))
                    _nameController.SetCurrentName(data.StorageName);
            }

            Subscribe(true);
        }

        public override void Initialize()
        {
            
            _storageAmount = GameObjectHelpers.FindGameObject(gameObject, "StorageAmount").GetComponent<Text>();

            var grid = GameObjectHelpers.FindGameObject(gameObject, "Grid"); 
            if (grid != null)
            {
                foreach (Transform invItem in grid.transform)
                {
                    var invButton = invItem.gameObject.EnsureComponent<InventoryButton>();
                    invButton.ButtonMode = InterfaceButtonMode.Background;
                    invButton.BtnName = "InventoryBTN";
                    invButton.OnButtonClick += OnButtonClick;
                    _inventoryButtons.Add(invButton);
                }
            }


            if (_dumpContainer == null)
            {
                _dumpContainer = gameObject.AddComponent<DumpContainer>();
                _dumpContainer.Initialize(transform,AuxPatchers.AlterraStorageDumpContainerTitle(),this);

            }

            if (_colorManager == null)
            {
                _colorManager = gameObject.AddComponent<ColorManager>();
                _colorManager.Initialize(gameObject, AlterraHub.BaseOpaqueExterior);
            }

            if (_storageContainer == null)
            {
                _storageContainer = gameObject.GetComponent<StorageContainer>();
                _storageContainer.enabled = false;
            }


            _labelText = GameObjectHelpers.FindGameObject(gameObject, "ContainerLabel").GetComponent<Text>();
            var label = GameObjectHelpers.FindGameObject(gameObject, "ContainerLabel").AddComponent<InterfaceButton>();
            label.ButtonMode = InterfaceButtonMode.TextColor;
            label.TextLineOne = AuxPatchers.Rename();
            label.TextComponent = _labelText;
            label.OnButtonClick += (s, o) => { _nameController.Show(); };

            if (_nameController == null)
            {
                _nameController = gameObject.AddComponent<NameController>();
                _nameController.Initialize(AuxPatchers.Submit(),AuxPatchers.RenameAlterraStorage());
                _nameController.OnLabelChanged += OnLabelChanged;
                _nameController.SetCurrentName("Remote Storage");
            }

            var canvas = gameObject.GetComponentInChildren<Canvas>();
            _interactionHelper = canvas.gameObject.AddComponent<InterfaceInteraction>();

            _inventoryGrid = gameObject.EnsureComponent<GridHelperV2>();
            _inventoryGrid.OnLoadDisplay += OnLoadItemsGrid;
            _inventoryGrid.Setup(12, gameObject, Color.gray, Color.white, OnButtonClick);

            _paginatorController = GameObjectHelpers.FindGameObject(gameObject, "Paginator").AddComponent<PaginatorController>();
            _paginatorController.Initialize(this);

            MaterialHelpers.ChangeEmissionColor(AlterraHub.BaseDecalsEmissiveController, gameObject, Color.cyan);

            UpdateStorageCount();

            InvokeRepeating(nameof(RefreshUI), .5f, .5f);

            IsInitialized = true;
        }

        private void OnDisable()
        {
            Subscribe(false);
            if (_storageContainer != null)
            {
                _storageContainer.enabled = false;
            }
        }

        private void Subscribe(bool state)
        {
            if (_subscribed == state)
            {
                return;
            }
            if (_storageContainer?.container == null)
            {
                QuickLogger.Debug("AlterraStorager.Subscribe(): container null; will retry next frame");
                return;
            }
            if (_subscribed)
            {
                _storageContainer.container.onAddItem -= OnStorageUpdate;
                _storageContainer.container.onRemoveItem -= OnStorageUpdate;
                _storageContainer.container.isAllowedToAdd = null;
                _storageContainer.container.isAllowedToRemove = null;
            }
            else
            {
                _storageContainer.container.onAddItem += OnStorageUpdate;
                _storageContainer.container.onRemoveItem += OnStorageUpdate;
                _storageContainer.container.isAllowedToAdd = IsAllowedToAdd;
            }
            _subscribed = state;
        }

        private void OnStorageUpdate(InventoryItem item)
        {
            _inventoryGrid.DrawPage();
            UpdateStorageCount();
        }


        private void OnLabelChanged(string arg1, NameController arg2)
        {
            _labelText.text = arg1;
        }

        public const string InventoryPoolTag = "AlterraInventoryTag";

        public override void RefreshUI()
        {
           _inventoryGrid?.DrawPage();
        }

        private void UpdateStorageCount()
        {
            if (_storageAmount == null) return;
            _storageAmount.text = AuxPatchers.AlterraStorageAmountFormat(_storageContainer?.container?.count ?? 0, MAXSTORAGE);
        }

        private void OnButtonClick(string arg1, object arg2)
        {
            switch (arg1)
            {
                case "InventoryBTN":
                    var size = TechDataHelpers.GetItemSize((TechType) arg2);
                    if (Inventory.main.HasRoomFor(size.x,size.y))
                    {
                        Pickupable item = RemoveItemFromContainer((TechType)arg2);
                        if (item != null)
                            PlayerInteractionHelper.GivePlayerItem(item);
                    }
                    break;
            }
        }

        private void OnLoadItemsGrid(DisplayData data)
        {
            try
            {
                if (_isBeingDestroyed || _storageContainer == null || _inventoryButtons == null || _inventoryGrid == null || _paginatorController == null) return;
               
                var grouped = _storageContainer.container?._items;

                if (grouped == null) return;

                if (data.EndPosition > grouped.Count)
                {
                    data.EndPosition = grouped.Count;
                }

                for (int i = 0; i < data.MaxPerPage; i++)
                {
                    _inventoryButtons[i].Reset();
                }

                int w = 0;

                for (int i = data.StartPosition; i < data.EndPosition; i++)
                {
                    _inventoryButtons[w++].Set(grouped.ElementAt(i).Key, grouped.ElementAt(i).Value.items.Count);
                }

                _inventoryGrid.UpdaterPaginator(grouped.Count);
                _paginatorController.ResetCount(_inventoryGrid.GetMaxPages());
            }
            catch (Exception e)
            {
                QuickLogger.Error("Error Caught");
                QuickLogger.Error($"Error Message: {e.Message}");
                QuickLogger.Error($"Error StackTrace: {e.StackTrace}");
            }
        }

        public override void OnProtoSerialize(ProtobufSerializer serializer)
        {
            string id = GetPrefabID();
            if (!IsInitialized || !IsConstructed || string.IsNullOrEmpty(id))
                return;

            Mod.SaveStorageMetadata(new AlterraStorageDataEntry
            {
                ID = id,
                ColorTemplate = _colorManager.SaveTemplate(),
                StorageName = _nameController.GetCurrentName()
            });
        }

        public override void OnProtoDeserialize(ProtobufSerializer serializer)
        {
            _isFromSave = true;
        }

        public override bool CanDeconstruct(out string reason)
        {
            if (StorageCount() > 0 || (_dumpContainer?.GetCount() ?? 0) > 0)
            {
                reason = AuxPatchers.ContainerNotEmpty();
                return false;
            }

            reason = string.Empty;
            return true;
        }

        public override void OnConstructedChanged(bool constructed)
        {
            IsConstructed = constructed;
            if (constructed && isActiveAndEnabled && !IsInitialized)
                Initialize();
        }

        internal void FlushPendingItems()
        {
            var pending = _dumpContainer?.GetItemsContainer();
            if (pending == null)
                return;

            foreach (InventoryItem item in pending.ToList())
            {
                pending.RemoveItem(item.item, true);
                if (!AddItemToContainer(item) && !(ItemsContainer?.Contains(item.item) ?? false))
                    pending.UnsafeAdd(item);
            }
        }

        public override void OnHandHover(GUIHand hand)
        {
            HandReticle main = HandReticle.main;

            if (!IsInitialized || !IsConstructed || _interactionHelper.IsInRange)
            {
                main.SetIcon(HandReticle.IconType.Default);
                return;
            }

            main.SetTextRaw(HandReticle.TextType.Hand, AuxPatchers.OpenAlterraStorage());

            main.SetIcon(HandReticle.IconType.Hand);
        }

        public void OnHandClick(GUIHand hand)
        {
            if (IsInitialized && IsConstructed && _interactionHelper!= null && !_interactionHelper.IsInRange)
            {
                _dumpContainer.OpenStorage();
            }
        }

        public override bool CanBeStored(int amount, TechType techType)
        {
            return amount >= 0 && amount <= GetContainerFreeSpace - (_dumpContainer?.GetCount() ?? 0);
        }

        public override bool AddItemToContainer(InventoryItem item)
        {
            if (item?.item == null || ItemsContainer == null || !CanBeStored(1, item.item.GetTechType()))
                return false;

            try
            {
                ItemsContainer.UnsafeAdd(item);
                return true;
            }
            catch (Exception e)
            {
                QuickLogger.Error(e.Message);
                QuickLogger.Error(e.StackTrace);
                QuickLogger.Error(AlterraHub.ErrorHasOccurred("0x0004"));
            }
            return false;
        }

        public bool IsAllowedToAdd(Pickupable pickupable, bool verbose)
        {
            return CanBeStored(1, pickupable.GetTechType());
        }

        public bool IsAllowedToRemoveItems()
        {
            return true;
        }

        public override Pickupable RemoveItemFromContainer(TechType techType)
        {
            return _storageContainer.container.RemoveItem(techType);
        }

        Dictionary<TechType, int> IFCSStorage.GetItemsWithin() => GetItemsWithin().ToDictionary(pair => pair.Key, pair => pair.Value);

        public override IEnumerable<KeyValuePair<TechType, int>> GetItemsWithin()
        {
            if (ItemsContainer?._items == null)
                yield break;

            foreach (var group in ItemsContainer._items)
                yield return new KeyValuePair<TechType, int>(group.Key, group.Value.items.Count);
        }

        public bool ContainsItem(TechType techType)
        {
            return _storageContainer.container.Contains(techType);
        }

        public ItemsContainer ItemsContainer => _storageContainer?.container;


        public int StorageCount()
        {
            return ItemsContainer?.count ?? 0;
        }

        public override bool ChangeBodyColor(ColorTemplate template)
        {
            return _colorManager.ChangeColor(template);
        }

        public override int GetMaxStorage()
        {
            return MAXSTORAGE;
        }

        public void GoToPage(int index)
        {
            _inventoryGrid.DrawPage(index);
        }

        public void GoToPage(int index, PaginatorController sender)
        {
            _inventoryGrid.DrawPage(index);
        }
    }
}

