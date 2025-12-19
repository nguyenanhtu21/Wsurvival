using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class EquipSlotUI : BaseSlotUI, IDropHandler
{
    public EquipSlotData slotData;
    public Image durabilityFill;

    public void Bind(EquipSlotData data)
    {
        slotData = data;
        RefreshUI();
    }

    public override bool HasItem()
    {
        return slotData != null && !slotData.IsEmpty;
    }

    public override void RefreshUI()
    {
        if (slotData == null || slotData.IsEmpty)
        {
            icon.enabled = false;
            icon.sprite = null;
            durabilityFill.enabled = false;
            return;
        }

        icon.enabled = true;
        icon.sprite = slotData.item.icon;
        durabilityFill.enabled = true;
        float percent = Mathf.Clamp01((float)slotData.durability / slotData.item.durability);
        durabilityFill.fillAmount = percent;
        durabilityFill.color = Color.Lerp(Color.red, Color.green, percent);
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        if (!HasItem()) return;

        InventoryDragHandler.Instance.BeginDrag(this);
        icon.enabled = false;
        durabilityFill.enabled = false;

    }

    // Kéo item vào equip slot
    public override void OnDrop(PointerEventData eventData)
    {
        var draggedSlot = InventoryDragHandler.Instance.originSlot;

        if (draggedSlot is ItemSlot itemSlot)
        {
            HandleEquipFromInventory(itemSlot);
            RefreshUI();
            itemSlot.RefreshUI();
            EquipManager.Instance.RefreshHUD();
        }

    }

    private void HandleEquipFromInventory(ItemSlot draggedSlot)
    {
        if (draggedSlot == null || draggedSlot.slotData == null) return;

        var draggedData = draggedSlot.slotData;
        if (draggedData.item == null) return;

        // Chỉ cho phép loại vũ khí hoặc công cụ
        if (draggedData.item.type != ItemData.ItemType.Weapon &&
            draggedData.item.type != ItemData.ItemType.Tool)
        {
            Debug.Log("Không thể trang bị vật phẩm này!");
            return;
        }

        // Nếu đang có item đang trang bị, swap lại
        if (!slotData.IsEmpty)
        {
            ItemData tempItem = slotData.item;
            int tempDurability = slotData.durability;

            slotData.item = draggedData.item;
            slotData.durability = draggedData.durability;

            draggedData.item = tempItem;
            draggedData.durability = tempDurability;
        }
        else
        {
            slotData.item = draggedData.item;
            slotData.durability = draggedData.durability;
            draggedData.Clear();
        }

        RefreshUI();
        draggedSlot.RefreshUI();
        EquipManager.Instance.RefreshHUD();

        // Equip tool tương ứng
        int slotIndex = EquipManager.Instance.equipData.slots.IndexOf(slotData);
        EquipManager.Instance.EquipToolAtSlot(slotIndex);
    }


    public void UnequipToInventory(ItemSlot targetSlot)
    {
        if (slotData == null || slotData.IsEmpty) return;
        if (targetSlot == null || targetSlot.slotData == null) return;

        // Nếu slot trống, đặt item + durability vào
        if (targetSlot.slotData.IsEmpty)
        {
            targetSlot.slotData.item = slotData.item;
            targetSlot.slotData.quantity = 1;
            targetSlot.slotData.durability = slotData.durability;
            slotData.Clear();
        }
        else
        {
            // Hoán đổi cả durability
            ItemData tempItem = targetSlot.slotData.item;
            int tempDurability = targetSlot.slotData.durability;

            targetSlot.slotData.item = slotData.item;
            targetSlot.slotData.durability = slotData.durability;

            slotData.item = tempItem;
            slotData.durability = tempDurability;
        }

        // Cập nhật UI & HUD
        EquipManager.Instance.UnequipSlot(EquipManager.Instance.inventoryEquipSlots.IndexOf(this));
        targetSlot.RefreshUI();
        RefreshUI();
        EquipManager.Instance.RefreshHUD();
    }

}
