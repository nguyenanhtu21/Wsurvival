using UnityEngine;
using UnityEngine.EventSystems;

public class CookSlot : BaseSlotUI
{
    public ItemData cookMaterial;


    void Start()
    {
        RefreshUI();
    }
    public override bool HasItem()
    {
        if (cookMaterial)
        {
            return true;
        }
        return false;
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        return;
    }

    public override void OnDrop(PointerEventData eventData)
    {
        var draggedFrom = InventoryDragHandler.Instance.originSlot;
        if (draggedFrom is ItemSlot itemSlot)
        {
            AddCookMaterial(itemSlot);
            itemSlot.RefreshUI();
        }
        else
        {
            return;
        }
    }

    public void AddCookMaterial(ItemSlot draggedSlot)
    {
        if (draggedSlot == null || draggedSlot.slotData == null) return;
        var draggedData = draggedSlot.slotData;
        if (draggedData.item == null) return;

        if (draggedData.item.canCook == false)
        {
            Debug.Log("Không thể nấu vật phẩm này!");
            return;
        }

        if(cookMaterial!=null) return;

        cookMaterial = draggedData.item;
        icon.sprite = draggedData.item.icon;
        draggedData.Clear();

        RefreshUI();
    }

    public override void RefreshUI()
    {
        if (cookMaterial == null)
        {
            icon.enabled = false;
        }
        else
        {
            icon.enabled = true;
        }
    }


}