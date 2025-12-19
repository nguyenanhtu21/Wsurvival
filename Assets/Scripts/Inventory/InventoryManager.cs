using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("References")]
    public GameObject inventoryUI;
    public InventoryData inventoryData;
    public List<ItemSlot> uiSlots = new List<ItemSlot>();
    public event Action OnInventoryChanged;
    public event Action OnInventoryUpdated;


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        RefreshUI();
    }

    public bool AddItem(ItemData item, int amount = 1)
    {
        if (item == null) return false;
        SoundManager.Instance.PlayPickUp();

        if (item.isStackable)
        {
            foreach (var slot in inventoryData.slots)
            {
                if (slot.item == item)
                {
                    slot.quantity += amount;
                    RefreshUI();
                    OnInventoryChanged?.Invoke();
                    return true;
                }
            }
        }

        // Tìm slot trống
        foreach (var slot in inventoryData.slots)
        {
            if (slot.IsEmpty)
            {
                slot.item = item;
                slot.quantity = amount;
                slot.InitializeDurability();
                RefreshUI();
                OnInventoryChanged?.Invoke();
                return true;
            }
        }

        Debug.Log("Inventory đầy!");
        return false;
    }

    // Xóa vật phẩm khỏi InventoryData
    public bool RemoveItem(ItemData item, int amount = 1)
    {
        foreach (var slot in inventoryData.slots)
        {
            if (slot.item == item)
            {
                slot.quantity -= amount;
                if (slot.quantity <= 0)
                    slot.Clear();

                RefreshUI();
                OnInventoryChanged?.Invoke();
                return true;
            }
        }

        return false;
    }

    //Xóa tất cả vật phẩm khỏi InventoryData
    public void ClearInventory()
    {
        foreach (var slot in inventoryData.slots)
        {
            slot.Clear();
        }
        RefreshUI();
        OnInventoryChanged?.Invoke();
    }

    // Làm mới giao diện
    public void RefreshUI()
    {
        for (int i = 0; i < uiSlots.Count; i++)
        {
            if (i < inventoryData.slots.Count)
                uiSlots[i].Bind(inventoryData.slots[i]);
            else
                uiSlots[i].Bind(null);
        }
         OnInventoryUpdated?.Invoke(); 
    }

    // Dọn slot UI
    public void ClearSlot(ItemSlot slot)
    {
        if (slot.slotData != null)
            slot.slotData.Clear();

        slot.icon.sprite = null;
        slot.icon.enabled = false;
        slot.quantityText.enabled = false;
        slot.quantityText.text = "";
    }

    public bool HasItem(ItemData item, int amount = 1)
    {
        foreach (var slot in inventoryData.slots)
        {
            if (slot != null && slot.item == item && slot.quantity >= amount)
                return true;
        }
        return false;
    }


    public int GetItemCount(ItemData item)
    {
        int total = 0;

        if (inventoryData == null || inventoryData.slots == null)
        {
            Debug.LogWarning("InventoryData hoặc slots chưa được khởi tạo!");
            return 0;
        }

        foreach (var slot in inventoryData.slots)
        {
            if (slot != null && slot.item == item)
            {
                total += slot.quantity;
            }
        }

        return total;
    }
}
