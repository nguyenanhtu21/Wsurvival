using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ItemSlot : BaseSlotUI,
    IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    [Header("UI References")]
    public TextMeshProUGUI quantityText;
    public Image slotBackground;
    public Sprite unselectedBackground;
    public Sprite selectedBackground;
    public Image durabilityFill;
    public SlotData slotData;

    void Start()
    {
        Deselect();
    }

    public void Bind(SlotData data)
    {
        slotData = data;
        RefreshUI();
    }

    public override bool HasItem()
    {
        return slotData != null && !slotData.IsEmpty;
    }

    // Khi click vào slot
    public void OnPointerClick(PointerEventData eventData)
    {
        if (slotData == null || slotData.IsEmpty)
        {
            InventoryUI.Instance.HideItemDescription();
            InventoryUI.Instance.DeselectCurrentSlot();
            return;
        }

        SoundManager.Instance.PlayClick();
        InventoryUI.Instance.SelectSlot(this);
        InventoryUI.Instance.ShowItemDescription(slotData.item);
        Select();
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        if (!HasItem()) return;

        InventoryDragHandler.Instance.BeginDrag(this);
        icon.enabled = false;
        durabilityFill.enabled = false;
        quantityText.enabled = false;
    }

    public void Select() => slotBackground.sprite = selectedBackground;
    public void Deselect() => slotBackground.sprite = unselectedBackground;

    public override void OnDrop(PointerEventData eventData)
    {
        var draggedFrom = InventoryDragHandler.Instance.originSlot;
        if (draggedFrom == null || draggedFrom == this) return;

        if (draggedFrom is EquipSlotUI equipSlot)
        {
            equipSlot.UnequipToInventory(this);
            draggedFrom.RefreshUI();
            RefreshUI();
            return;
        }

        if (draggedFrom is LootSlot lootSlot)
        {
            lootSlot.TryTransferTo(this);
            draggedFrom.RefreshUI();
            RefreshUI();
            return;
        }

        if (draggedFrom is ItemSlot itemSlot)
        {
            HandleItemSlotDrop(itemSlot);
            InventoryManager.Instance.RefreshUI();
            return;
        }
    }

    private void HandleItemSlotDrop(ItemSlot fromSlot)
    {
        if (fromSlot.slotData == null || fromSlot.slotData.IsEmpty) return;

        var fromData = fromSlot.slotData;
        var toData = slotData;

        if (toData == null || toData.IsEmpty)
        {
            slotData.item = fromData.item;
            slotData.quantity = fromData.quantity;
            slotData.durability = fromData.durability;

            fromData.Clear();
            fromSlot.RefreshUI();
            RefreshUI();
            return;
        }

        if (toData.item == fromData.item && toData.item.isStackable)
        {
            int total = toData.quantity + fromData.quantity;
            int maxStack = toData.item.maxStack;

            if (total <= maxStack)
            {

                toData.quantity = total;
                fromData.Clear();
            }
            else
            {
                int canAdd = maxStack - toData.quantity;
                if (canAdd > 0)
                {
                    toData.quantity += canAdd;
                    fromData.quantity -= canAdd;
                }
            }

            fromSlot.RefreshUI();
            RefreshUI();
            return;
        }

        SwapSlots(fromSlot);
        fromSlot.RefreshUI();
        RefreshUI();
    }

    private void SwapSlots(ItemSlot other)
    {
        if (slotData == null || other.slotData == null) return;

        ItemData tempItem = slotData.item;
        int tempQuantity = slotData.quantity;
        int tempDurability = slotData.durability;

        slotData.item = other.slotData.item;
        slotData.quantity = other.slotData.quantity;
        slotData.durability = other.slotData.durability;

        other.slotData.item = tempItem;
        other.slotData.quantity = tempQuantity;
        other.slotData.durability = tempDurability;
    }

    public override void RefreshUI()
    {
        if (slotData == null || slotData.item == null || slotData.IsEmpty)
        {
            icon.enabled = false;
            icon.sprite = null;
            quantityText.enabled = false;
            durabilityFill.enabled = false;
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

        if (slotData.item.type == ItemData.ItemType.Tool || slotData.item.type == ItemData.ItemType.Weapon)
        {
            durabilityFill.enabled = true;

            float percent = 1f;
            if (slotData.item.durability > 0)
                percent = Mathf.Clamp01((float)slotData.durability / slotData.item.durability);

            durabilityFill.fillAmount = percent;
            durabilityFill.color = Color.Lerp(Color.red, Color.green, percent);
        }
        else
        {
            durabilityFill.enabled = false;
        }
    }
}
