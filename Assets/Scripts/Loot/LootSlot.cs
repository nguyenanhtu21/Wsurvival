using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LootSlot : BaseSlotUI
{
    public TextMeshProUGUI quantityText;
    public SlotData slotData;

    public override bool HasItem()
    {
        return slotData != null && !slotData.IsEmpty;
    }

    public void Bind(SlotData data)
    {
        slotData = data;
        RefreshUI();
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        if (!HasItem()) return;

        InventoryDragHandler.Instance.BeginDrag(this);
        icon.enabled = false;
        quantityText.enabled = false;
    }

    public override void OnDrop(PointerEventData eventData)
    {
        // LootSlot không nhận drop — chỉ là nguồn kéo
        return;
    }

    public override void RefreshUI()
    {
        if (slotData == null || slotData.item == null || slotData.IsEmpty)
        {
            icon.enabled = false;
            icon.sprite = null;
            quantityText.enabled = false;
            quantityText.text = "";
            return;
        }

        icon.enabled = true;
        icon.sprite = slotData.item.icon;

        if (slotData.item.isStackable)
        {
            quantityText.enabled = true;
            quantityText.text = slotData.quantity.ToString();
        }
        else
        {
            quantityText.enabled = false;
            quantityText.text = "";
        }
    }

    /// <summary>
    /// Gọi khi thả vào ItemSlot (Inventory Slot)
    /// </summary>
    public void TryTransferTo(ItemSlot targetSlot)
    {
        if (!HasItem() || targetSlot == null) return;

        var lootItem = slotData.item;
        var lootQty = slotData.quantity;

        // Slot trống
        if (targetSlot.slotData == null || targetSlot.slotData.IsEmpty)
        {
            targetSlot.slotData.item = lootItem;
            targetSlot.slotData.quantity = lootQty;
            targetSlot.slotData.InitializeDurability();
            ClearLootSlot();
            targetSlot.RefreshUI();
            InventoryManager.Instance.RefreshUI();
            return;
        }

        // Nếu cùng loại item và stackable
        if (targetSlot.slotData.item == lootItem && lootItem.isStackable)
        {
            int total = targetSlot.slotData.quantity + lootQty;
            int maxStack = lootItem.maxStack;

            if (total <= maxStack)
            {
                // Gộp hết
                targetSlot.slotData.quantity = total;
                ClearLootSlot();
            }
            else
            {
                // Chỉ gộp được phần dư
                int canAdd = maxStack - targetSlot.slotData.quantity;
                if (canAdd > 0)
                {
                    targetSlot.slotData.quantity += canAdd;
                    slotData.quantity -= canAdd;
                }
            }

            targetSlot.RefreshUI();
            RefreshUI();
            InventoryManager.Instance.RefreshUI();
            return;
        }

        // Nếu khác loại hoặc không stack được → không cho thả
        Debug.Log("Không thể thả vào slot này (đã chứa vật phẩm khác hoặc không stack được).");
    }

    private void ClearLootSlot()
    {
        if (slotData == null) return;
        slotData.Clear();
        RefreshUI();
    }
}
