using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [Tooltip("Every ItemData asset in the game, so the inventory can show names and icons.")]
    [SerializeField] ItemData[] itemLibrary;

    private Dictionary<string, int> items = new Dictionary<string, int>();

    // Items taken from a shop shelf and not paid yet: shop id -> (item id -> amount). Part of `items` too.
    // shortcut: not saved, so a loaded game counts them as paid; save them if saving inside shops is added.
    private readonly Dictionary<string, Dictionary<string, int>> unpaid = new Dictionary<string, Dictionary<string, int>>();

    public ItemData[] ItemLibrary => itemLibrary;

    // Fired whenever the contents change (used by the inventory UI)
    public event Action Changed;

    public void AddItem(string itemName, int amount = 1)
    {
        if (string.IsNullOrWhiteSpace(itemName) || amount <= 0)
            return;

        if (items.ContainsKey(itemName))
        {
            items[itemName] += amount;
        }
        else
        {
            items.Add(itemName, amount);
        }

        Debug.Log($"Got {itemName} x{amount}. Total: {GetItemCount(itemName)}");
        Changed?.Invoke();
    }

    public bool RemoveItem(string itemName, int amount = 1)
    {
        if (string.IsNullOrWhiteSpace(itemName) || amount <= 0)
            return false;

        if (!items.ContainsKey(itemName) || items[itemName] < amount)
            return false;

        items[itemName] -= amount;

        if (items[itemName] == 0)
        {
            items.Remove(itemName);
        }

        Debug.Log($"Removed {itemName} x{amount}.");
        CapUnpaid(itemName);
        Changed?.Invoke();
        return true;
    }

    public int GetItemCount(string itemName)
    {
        if (items.TryGetValue(itemName, out int amount))
        {
            return amount;
        }

        return 0;
    }

    public bool HasItem(string itemName, int amount = 1)
    {
        return GetItemCount(itemName) >= amount;
    }

    // Looks up the ItemData asset for an item id (null if it isn't in the Item Library)
    public ItemData FindItemData(string itemId)
    {
        if (itemLibrary == null) return null;

        foreach (ItemData data in itemLibrary)
        {
            if (data != null && data.itemId == itemId) return data;
        }

        return null;
    }

    // ---------- Save / load ----------

    // Read-only view of everything the player carries
    public IReadOnlyDictionary<string, int> All => items;

    // Sets an item count directly, without a log message (used when loading)
    public void SetItem(string itemName, int amount)
    {
        if (string.IsNullOrWhiteSpace(itemName)) return;

        if (amount <= 0)
            items.Remove(itemName);
        else
            items[itemName] = amount;

        CapUnpaid(itemName);
        Changed?.Invoke();
    }

    public void Clear()
    {
        items.Clear();
        unpaid.Clear();
        Changed?.Invoke();
    }

    // ---------- Paying at the register ----------

    /// <summary>Adds items taken from a shelf of this shop; they stay unpaid until PayAll(shopId).</summary>
    public void AddUnpaid(string shopId, string itemName, int amount)
    {
        if (string.IsNullOrEmpty(shopId) || string.IsNullOrWhiteSpace(itemName) || amount <= 0) return;
        if (!unpaid.TryGetValue(shopId, out var list)) unpaid[shopId] = list = new Dictionary<string, int>();
        list.TryGetValue(itemName, out int have);
        list[itemName] = have + amount;
        AddItem(itemName, amount);
    }

    /// <summary>How many of this item in the bag are not paid yet (all shops).</summary>
    public int UnpaidCount(string itemName)
    {
        int count = 0;
        foreach (var list in unpaid.Values)
            if (list.TryGetValue(itemName, out int n)) count += n;
        return count;
    }

    /// <summary>How many unpaid items in the bag come from this shop.</summary>
    public int UnpaidIn(string shopId)
    {
        int count = 0;
        if (shopId != null && unpaid.TryGetValue(shopId, out var list))
            foreach (int n in list.Values) count += n;
        return count;
    }

    /// <summary>Pays every item taken in this shop. Returns how many were paid.</summary>
    public int PayAll(string shopId)
    {
        int count = UnpaidIn(shopId);
        if (count == 0) return 0;
        unpaid.Remove(shopId);
        Debug.Log($"Paid {count} item(s) at {shopId}.");
        Changed?.Invoke();
        return count;
    }

    // Items given away or used up count as the unpaid ones last, so the bag never owes more than it holds
    void CapUnpaid(string itemName)
    {
        int extra = UnpaidCount(itemName) - GetItemCount(itemName);
        foreach (var list in unpaid.Values)
        {
            if (extra <= 0) break;
            if (!list.TryGetValue(itemName, out int n)) continue;
            int take = Mathf.Min(n, extra);
            extra -= take;
            if (n - take > 0) list[itemName] = n - take; else list.Remove(itemName);
        }
    }
}