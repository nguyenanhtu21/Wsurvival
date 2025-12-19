using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance;
    //Pick up UI
    [Header("Pick up UI")]
    public TextMeshProUGUI promptText;
    public GameObject pickupPromtUI;

    //Item DesciptionUI
    [Header("Item Description")]
    public Image itemDesIcon;
    public TextMeshProUGUI itemDesName;
    public TextMeshProUGUI itemDesText;
    public Button useButton;
    public Button discardButton;

    [Header("Effect Section")]
    public GameObject effectPanel;
    public TextMeshProUGUI healthAmountText;
    public TextMeshProUGUI hungerAmountText;
    public TextMeshProUGUI thirstAmountText;

    [Header("Drop Quantity UI")]
    public GameObject dropQuantityPanel;
    public TextMeshProUGUI dropQuantityText;
    public Slider dropQuantitySlider;
    public Button confirmDropButton;
    public Button cancelDropButton;

    //Slot
    private ItemSlot currentSelectedSlot;
    private ItemSlot slotToDrop;


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        HidePrompt();
        HideItemDescription();
        useButton.gameObject.SetActive(false);
        discardButton.gameObject.SetActive(false);
        confirmDropButton.onClick.AddListener(ConfirmDrop);
        cancelDropButton.onClick.AddListener(CancelDrop);
        dropQuantitySlider.onValueChanged.AddListener(OnDropQuantityChanged);
        dropQuantityPanel.SetActive(false);
        effectPanel.SetActive(false);
    }


    public void ShowItemDescription(ItemData data)
    {
        if (data != null)
        {
            itemDesIcon.sprite = data.icon;
            itemDesName.text = data.itemName;
            itemDesText.text = data.description;

            itemDesIcon.gameObject.SetActive(true);
            itemDesName.gameObject.SetActive(true);
            itemDesText.gameObject.SetActive(true);

            discardButton.gameObject.SetActive(true);

            if (data.type == ItemData.ItemType.Consumable)
            {
                effectPanel.SetActive(true);

                // Gán giá trị và đổi màu theo dương/âm
                SetEffectText(healthAmountText, data.restoreHealth);
                SetEffectText(hungerAmountText, data.restoreHunger);
                SetEffectText(thirstAmountText, data.restoreThirst);
            }
            else
            {
                effectPanel.SetActive(false);
            }

            // Nút Dùng chỉ hiện khi là Consumable
            if (data.type == ItemData.ItemType.Consumable)
                useButton.gameObject.SetActive(true);
            else
                useButton.gameObject.SetActive(false);
        }

    }

    private void SetEffectText(TextMeshProUGUI text, float value)
    {
        if (value == 0)
        {
            text.text = "0";
            text.color = Color.gray;
            return;
        }

        text.text = (value > 0 ? "+" : "") + value.ToString();
        text.color = value > 0 ? Color.green : Color.red;
    }


    public void HideItemDescription()
    {
        if (currentSelectedSlot == null || currentSelectedSlot.slotData == null
         || currentSelectedSlot.slotData.quantity <= 0)
        {
            itemDesIcon.gameObject.SetActive(false);
            itemDesName.gameObject.SetActive(false);
            itemDesText.gameObject.SetActive(false);
            effectPanel.SetActive(false);
        }

    }

    // Khi ấn nút Dùng
    public void OnClickUse()
    {
        if (currentSelectedSlot == null || currentSelectedSlot.slotData == null) return;

        ItemData data = currentSelectedSlot.slotData.item;
        if (data.type == ItemData.ItemType.Consumable)
        {
            ProgressUI.Instance.StartProgress($"Using {data.itemName}", data.useTime, () =>
            {
                PlayerStatus.Instance.Heal(data.restoreHealth);
                PlayerStatus.Instance.Eat(data.restoreHunger, data.restoreThirst);

                InventoryManager.Instance.RemoveItem(data, 1);

                RefreshUIAfterUse();
            });
            // // Gọi logic sử dụng vật phẩm
            // PlayerStatus.Instance.Heal(data.restoreHealth);
            // PlayerStatus.Instance.Eat(data.restoreHunger, data.restoreThirst);

            // // Trừ 1 vật phẩm
            // InventoryManager.Instance.RemoveItem(data, 1);
        }

        RefreshUIAfterUse();
    }

    private void RefreshUIAfterUse()
    {
        InventoryManager.Instance.RefreshUI();
        HideItemDescription();
    }

    public void SelectSlot(ItemSlot slot)
    {
        if (currentSelectedSlot != null)
        {
            currentSelectedSlot.Deselect();
        }

        currentSelectedSlot = slot;
    }

    public void DeselectCurrentSlot()
    {
        if (currentSelectedSlot != null)
        {
            currentSelectedSlot.Deselect();
            currentSelectedSlot = null;
        }
    }

    public void ShowPrompt(string message)
    {
        promptText.text = message;
        pickupPromtUI.SetActive(true);
    }

    public void HidePrompt()
    {
        pickupPromtUI.SetActive(false);
    }

    public void OnClickDiscard()
    {
        if (currentSelectedSlot == null || currentSelectedSlot.slotData.item == null) return;

        ItemData data = currentSelectedSlot.slotData.item;
        int currentAmount = 1;
        int.TryParse(currentSelectedSlot.quantityText.text, out currentAmount);

        if (data.isStackable && currentAmount > 1)
        {
            slotToDrop = currentSelectedSlot;
            dropQuantityPanel.SetActive(true);

            dropQuantitySlider.minValue = 1;
            dropQuantitySlider.maxValue = currentAmount;
            dropQuantitySlider.value = 1;
            dropQuantityText.text = "1";
        }
        else
        {
            InventoryManager.Instance.RemoveItem(data, 1);
            InventoryManager.Instance.RefreshUI();
            HideItemDescription();
        }
    }

    public void OnDropQuantityChanged(float value)
    {
        dropQuantityText.text = ((int)value).ToString();
    }

    private void ConfirmDrop()
    {
        if (slotToDrop == null || slotToDrop.slotData.item == null) return;

        int amountToDrop = (int)dropQuantitySlider.value;

        InventoryManager.Instance.RemoveItem(slotToDrop.slotData.item, amountToDrop);
        InventoryManager.Instance.RefreshUI();
        SoundManager.Instance.PlayDrop();
        dropQuantityPanel.SetActive(false);
        HideItemDescription();

        slotToDrop = null;
    }

    private void CancelDrop()
    {
        dropQuantityPanel.SetActive(false);
        slotToDrop = null;
    }


}
