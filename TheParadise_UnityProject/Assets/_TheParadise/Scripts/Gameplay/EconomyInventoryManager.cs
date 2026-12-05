using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheParadise.Gameplay
{
    [Serializable]
    public struct InventoryEntry
    {
        public string itemId;
        public int quantity;
    }

    /// <summary>
    /// Manages Anurag's Cash (INR), Respect points, and Inventory items
    /// for 24/7 Mini-Mart purchases, mission rewards, and Save/Load persistence.
    /// </summary>
    public class EconomyInventoryManager : MonoBehaviour
    {
        public static EconomyInventoryManager Instance { get; private set; }

        [SerializeField] private int startingCash = 1500;
        private readonly Dictionary<string, int> _inventory = new Dictionary<string, int>();

        public int Cash { get; private set; }
        public int Respect { get; private set; }

        public event Action<int, int> OnEconomyChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            Cash = startingCash;
        }

        public void AddReward(int cashAmount, int respectAmount)
        {
            Cash += Mathf.Max(0, cashAmount);
            Respect += Mathf.Max(0, respectAmount);
            OnEconomyChanged?.Invoke(Cash, Respect);
        }

        public bool TrySpendCash(int amount)
        {
            if (amount < 0 || Cash < amount) return false;
            Cash -= amount;
            OnEconomyChanged?.Invoke(Cash, Respect);
            return true;
        }

        public void AddItem(string itemId, int count = 1)
        {
            if (string.IsNullOrEmpty(itemId) || count <= 0) return;
            _inventory.TryGetValue(itemId, out int current);
            _inventory[itemId] = current + count;
        }

        public int GetItemCount(string itemId)
        {
            return _inventory.TryGetValue(itemId, out int count) ? count : 0;
        }

        public List<InventoryEntry> ExportInventory()
        {
            var list = new List<InventoryEntry>();
            foreach (var kv in _inventory)
            {
                list.Add(new InventoryEntry { itemId = kv.Key, quantity = kv.Value });
            }
            return list;
        }

        public void ImportState(int cash, int respect, List<InventoryEntry> items)
        {
            Cash = cash;
            Respect = respect;
            _inventory.Clear();
            if (items != null)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    _inventory[items[i].itemId] = items[i].quantity;
                }
            }
            OnEconomyChanged?.Invoke(Cash, Respect);
        }
    }
}
