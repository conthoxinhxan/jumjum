using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerItemUse : MonoBehaviour
{
    private PlayerInput _input;
    private PlayerHealth _health;
    public event Action<int> HealingItemCountChanged;
    public event Action InventoryChanged;

    public List<UseableItem> UseableItems { get; private set; } = new();
    public List<ItemBase> Inventory { get; private set; } = new();

    private void Awake()
    {
        _input = GetComponent<PlayerInput>();
        _health = GetComponent<PlayerHealth>();
    }

    private void OnEnable()
    {
        if (_input != null)
        {
            _input.InteractPressed += UseCurrentItem;
        }
    }

    private void OnDisable()
    {
        if (_input != null)
        {
            _input.InteractPressed -= UseCurrentItem;
        }
    }

    public void Initialize(PlayerInventoryData inventory)
    {
        Inventory.Clear();
        UseableItems.Clear();

        if (inventory?.Items == null)
        {
            AddHealingItem(3);
            return;
        }

        foreach (var savedItem in inventory.Items)
        {
            if (savedItem == null || savedItem.Quantity < 0)
            {
                continue;
            }

            AddToInventory(new ItemBase
            {
                Name = savedItem.Name,
                Quantity = savedItem.Quantity,
                Description = savedItem.Description,
                AddressableKeyUI = savedItem.AddressableKeyUI,
                AddressableKeyGameObject = savedItem.AddressableKeyGameObject,
                Type = savedItem.Type
            });
        }

        NotifyInventoryChanged(FindItem(HealItem.ItemName));
    }

    public void AddItem(ItemBase newItem)
    {
        var stack = AddToInventory(newItem);
        if (stack != null)
        {
            NotifyInventoryChanged(stack);
        }
    }

    public void AddHealingItem(int quantity = 1)
    {
        AddItem(new HealItem(_health, quantity));
    }

    public bool CanUseItem(ItemBase item)
    {
        return item is UseableItem usable && usable.Quantity > 0 && UseableItems.Contains(usable);
    }

    public bool TryUseItem(ItemBase item)
    {
        if (!CanUseItem(item))
        {
            return false;
        }

        var usable = (UseableItem)item;
        usable.Quantity--;
        usable.Use();
        NotifyInventoryChanged(usable);
        return true;
    }

    private ItemBase AddToInventory(ItemBase newItem)
    {
        if (newItem == null || string.IsNullOrWhiteSpace(newItem.Name) || newItem.Quantity < 0)
        {
            return null;
        }

        if (IsHealingItem(newItem.Name) && newItem is not HealItem)
        {
            var healItem = new HealItem(_health, newItem.Quantity);
            healItem.Description = string.IsNullOrEmpty(newItem.Description) ? healItem.Description : newItem.Description;
            healItem.AddressableKeyUI = string.IsNullOrEmpty(newItem.AddressableKeyUI) ? healItem.AddressableKeyUI : newItem.AddressableKeyUI;
            healItem.AddressableKeyGameObject = newItem.AddressableKeyGameObject;
            healItem.Type = string.IsNullOrEmpty(newItem.Type) ? healItem.Type : newItem.Type;
            newItem = healItem;
        }

        if (newItem.Quantity == 0 && newItem is not HealItem)
        {
            return null;
        }

        var stack = FindItem(newItem.Name);
        if (stack != null)
        {
            stack.Quantity += newItem.Quantity;
            return stack;
        }

        Inventory.Add(newItem);
        if (newItem is UseableItem usable)
        {
            foreach (var existing in UseableItems)
            {
                existing.IsCurrentUse = false;
            }

            usable.IsCurrentUse = true;
            UseableItems.Add(usable);
        }

        return newItem;
    }

    private ItemBase FindItem(string itemName)
    {
        return Inventory.Find(item => string.Equals(item.Name, itemName, StringComparison.OrdinalIgnoreCase));
    }

    private static bool IsHealingItem(string itemName)
    {
        return string.Equals(itemName, HealItem.ItemName, StringComparison.OrdinalIgnoreCase);
    }

    private void NotifyInventoryChanged(ItemBase item)
    {
        if (item == null || IsHealingItem(item.Name))
        {
            HealingItemCountChanged?.Invoke(item?.Quantity ?? 0);
        }

        InventoryChanged?.Invoke();
    }

    private void UseCurrentItem()
    {
        var currentItem = UseableItems.Find(item => item.IsCurrentUse);
        if (currentItem == null && UseableItems.Count > 0)
        {
            currentItem = UseableItems[0];
        }

        TryUseItem(currentItem);
    }
}
