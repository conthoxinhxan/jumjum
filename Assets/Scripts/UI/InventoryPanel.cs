using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class InventoryPanel : MonoBehaviour
{
    private const string ItemPrefabAddress = "SampleTestItem";

    public Transform ItemsContainer;
    [SerializeField] private TMP_Text _itemDetails;
    [SerializeField] private Button _useButton;

    private readonly List<ItemBase> _visibleItems = new();
    private readonly List<ItemPanel> _slots = new();
    private PlayerItemUse _playerItemUse;
    private ItemBase _selectedItem;
    private AsyncOperationHandle<GameObject> _itemPrefab;
    private bool _isLoading;

    private void Awake()
    {
        _useButton.onClick.AddListener(UseSelectedItem);
    }

    public void Initialize(PlayerItemUse playerItemUse)
    {
        if (isActiveAndEnabled && _playerItemUse != null)
        {
            _playerItemUse.InventoryChanged -= Refresh;
        }

        _playerItemUse = playerItemUse;
        _selectedItem = null;
        if (isActiveAndEnabled)
        {
            BindInventory();
        }
    }

    private void OnEnable()
    {
        BindInventory();
    }

    private void BindInventory()
    {
        if (_playerItemUse != null)
        {
            _playerItemUse.InventoryChanged += Refresh;
        }

        Refresh();
    }

    private void OnDisable()
    {
        if (_playerItemUse != null)
        {
            _playerItemUse.InventoryChanged -= Refresh;
        }
    }

    private void OnDestroy()
    {
        AddressableLoader.ReleaseAsset(_itemPrefab);
    }

    private async void Refresh()
    {
        if (!isActiveAndEnabled || _isLoading)
        {
            return;
        }

        try
        {
            if (!_itemPrefab.IsValid() && _playerItemUse != null &&
                _playerItemUse.Inventory.Exists(item => item != null && item.Quantity > 0))
            {
                _isLoading = true;
                _itemDetails.text = "Loading inventory…";
                _useButton.gameObject.SetActive(false);

                var prefab = await AddressableLoader.LoadAssetAsync<GameObject>(ItemPrefabAddress);
                if (this == null)
                {
                    AddressableLoader.ReleaseAsset(prefab);
                    return;
                }

                if (!prefab.Result.TryGetComponent<ItemPanel>(out _) ||
                    !prefab.Result.TryGetComponent<Button>(out _))
                {
                    AddressableLoader.ReleaseAsset(prefab);
                    throw new InvalidOperationException($"{ItemPrefabAddress} requires ItemPanel and Button components.");
                }

                _itemPrefab = prefab;
            }

            if (isActiveAndEnabled)
            {
                RenderInventory();
            }
        }
        catch (Exception exception)
        {
            if (this != null)
            {
                _itemDetails.text = "Could not load inventory.";
                Debug.LogException(exception, this);
            }
        }
        finally
        {
            _isLoading = false;
        }
    }

    private void RenderInventory()
    {
        _visibleItems.Clear();
        if (_playerItemUse != null)
        {
            foreach (var item in _playerItemUse.Inventory)
            {
                if (item != null && item.Quantity > 0)
                {
                    _visibleItems.Add(item);
                }
            }
        }

        for (int i = 0; i < _visibleItems.Count; i++)
        {
            if (i == _slots.Count)
            {
                int index = i;
                var slot = Instantiate(_itemPrefab.Result, ItemsContainer);
                slot.GetComponent<Button>().onClick.AddListener(() => SelectItem(_visibleItems[index]));
                _slots.Add(slot.GetComponent<ItemPanel>());
            }

            _slots[i].Initialize(_visibleItems[i]);
        }

        for (int i = _visibleItems.Count; i < _slots.Count; i++)
        {
            _slots[i].Initialize(null);
        }

        if (!_visibleItems.Contains(_selectedItem))
        {
            _selectedItem = _visibleItems.Count > 0 ? _visibleItems[0] : null;
        }

        UpdateDetails();
    }

    private void SelectItem(ItemBase item)
    {
        _selectedItem = item;
        UpdateDetails();
    }

    private void UpdateDetails()
    {
        _itemDetails.text = _selectedItem == null
            ? "Inventory is empty."
            : $"{_selectedItem.Name} ×{_selectedItem.Quantity}\n\n{_selectedItem.Description}";
        _useButton.gameObject.SetActive(_playerItemUse != null && _playerItemUse.CanUseItem(_selectedItem));
    }

    private void UseSelectedItem()
    {
        _playerItemUse?.TryUseItem(_selectedItem);
    }
}
