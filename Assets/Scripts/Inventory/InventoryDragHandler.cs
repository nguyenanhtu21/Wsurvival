using UnityEngine;
using UnityEngine.UI;

public class InventoryDragHandler : MonoBehaviour
{
    public static InventoryDragHandler Instance;

    public Image dragIcon;
    [HideInInspector] public BaseSlotUI originSlot;

    private void Awake()
    {
        Instance = this;
        dragIcon.gameObject.SetActive(false);
    }

    public void BeginDrag(BaseSlotUI slot)
    {
        if (slot == null || !slot.HasItem()) return;

        originSlot = slot;

        if (slot.icon != null)
        {
            dragIcon.sprite = slot.icon.sprite;
            dragIcon.color = Color.white;
            dragIcon.gameObject.SetActive(true);
        }
    }

    public void Drag(Vector2 mousePosition)
    {
        dragIcon.transform.position = mousePosition;
    }

    public void EndDrag()
    {
        dragIcon.gameObject.SetActive(false);
        originSlot = null;
    }
}
