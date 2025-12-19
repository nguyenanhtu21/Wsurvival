using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Inventory/Inventory Data")]
public class InventoryData : ScriptableObject
{
    public List<SlotData> slots = new List<SlotData>();

    public int capacity = 20;

    private void OnEnable()
    {
        if (slots == null || slots.Count == 0)
        {
            for (int i = 0; i < capacity; i++)
                slots.Add(new SlotData());
        }
    }

    public bool AddItem(ItemData item, int amount = 1)
    {
        if (item == null) return false;

        // Gộp stack nếu có thể
        if (item.isStackable)
        {
            foreach (var slot in slots)
            {
                if (slot.item == item)
                {
                    slot.quantity += amount;
                    return true;
                }
            }
        }

        // Tìm slot trống
        foreach (var slot in slots)
        {
            if (slot.IsEmpty)
            {
                slot.item = item;
                slot.quantity = amount;
                return true;
            }
        }

        Debug.Log("Inventory đầy!");
        return false;
    }

    public bool RemoveItem(ItemData item, int amount = 1)
    {
        foreach (var slot in slots)
        {
            if (slot.item == item)
            {
                slot.quantity -= amount;
                if (slot.quantity <= 0) slot.Clear();
                return true;
            }
        }
        return false;
    }
}
