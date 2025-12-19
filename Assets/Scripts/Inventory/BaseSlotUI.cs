using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public abstract class BaseSlotUI : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    public Image icon;

    public abstract void OnBeginDrag(PointerEventData eventData);

    public virtual void OnDrag(PointerEventData eventData)
    {
        InventoryDragHandler.Instance.Drag(eventData.position);
    }

    public virtual void OnEndDrag(PointerEventData eventData)
    {
        InventoryDragHandler.Instance.EndDrag();
        RefreshUI();
    }
    public abstract void RefreshUI();
    public abstract bool HasItem();
    public abstract void OnDrop(PointerEventData eventData);
}
