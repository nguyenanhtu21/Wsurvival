using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CampfireUIManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject fuelUIPanel;
    public GameObject cookUIPanel;
    public TextMeshProUGUI fuelQtyText;
    public Button addFuelButton;
    public Button buildFireButton;
    public Button closeFuelButton;
    public Button closeCookButton;
    public Button cookButon;
    public Image cookProgressRadial;
    public CookSlot cookSlot;

    private Campfire currentCampfire;
    public float currentCookTime = 0f;
    private bool isCooking;
    private Coroutine cookingCoroutine;

    void Start()
    {
        // Đăng ký events
        Campfire.OnCampfireInteracted += OnCampfireInteracted;

        // Setup button listeners
        addFuelButton.onClick.AddListener(AddFuel);
        buildFireButton.onClick.AddListener(BuildFire);
        closeFuelButton.onClick.AddListener(CloseFuelUI);
        closeCookButton.onClick.AddListener(CloseCookUI);
        cookButon.onClick.AddListener(Cook);
        cookProgressRadial.fillAmount = 1;
    }

    private void OnCampfireInteracted(Campfire campfire)
    {
        currentCampfire = campfire;

        if (campfire.isBurning)
        {
            OpenCookUI();
        }
        else
        {
            OpenFuelUI();
            campfire.OnFuelUpdated += OnFuelUpdated;
        }

        RefreshPrompt();
    }

    private void RefreshPrompt()
    {
        InteractionManager.Instance.ForceRefreshPrompt();
    }

    private void OpenFuelUI()
    {
        fuelUIPanel.SetActive(true);
        cookUIPanel.SetActive(false);
        UIManager.Instance.ToggleFeatureUI();

        if (currentCampfire != null)
        {
            OnFuelUpdated(currentCampfire.currentFuelQty, currentCampfire.fuelRequireQuantity);
        }
    }

    private void OpenCookUI()
    {
        cookUIPanel.SetActive(true);
        fuelUIPanel.SetActive(false);
        UIManager.Instance.ToggleFeatureUI();
    }

    private void CloseFuelUI()
    {
        fuelUIPanel.SetActive(false);
        UIManager.Instance.ToggleFeatureUI();
        if (currentCampfire != null)
        {
            currentCampfire.OnFuelUpdated -= OnFuelUpdated;
            currentCampfire = null;
        }
    }

    private void CloseCookUI()
    {
        cookUIPanel.SetActive(false);
        UIManager.Instance.ToggleFeatureUI();
        if (currentCampfire != null)
        {
            currentCampfire.OnFuelUpdated -= OnFuelUpdated;
            currentCampfire = null;
        }
    }

    private void AddFuel()
    {
        currentCampfire?.AddFuel();
    }

    private void BuildFire()
    {
        currentCampfire?.BuildFire();
        CloseFuelUI();
    }

    private void OnFuelUpdated(int currentQty, int requiredQty)
    {
        fuelQtyText.text = $"{currentQty}/{requiredQty}";
        fuelQtyText.color = currentQty >= requiredQty ? Color.green : Color.red;
        buildFireButton.interactable = currentQty >= requiredQty;
    }

    void OnDestroy()
    {
        Campfire.OnCampfireInteracted -= OnCampfireInteracted;
    }

    public void Cook()
    {
        bool isBurning = currentCampfire.isBurning;
        if (cookSlot.cookMaterial != null && !isCooking && isBurning)
        {
            StartCooking();
        }
        else if (cookSlot.cookMaterial == null)
        {
            UIManager.Instance.ShowNotification("No cooking material!");
        }
        else if (!isBurning)
        {
            UIManager.Instance.ShowNotification("Need build a fire!");
        }
    }

    private void StartCooking()
    {
        isCooking = true;
        currentCookTime = 0f;

        // Hiển thị progress bar
        if (cookProgressRadial != null)
        {
            cookProgressRadial.gameObject.SetActive(true);
            cookProgressRadial.fillAmount = 0f;
        }

        // Bắt đầu coroutine nấu
        cookingCoroutine = StartCoroutine(CookingRoutine());
    }

    private IEnumerator CookingRoutine()
    {
        float cookTime = cookSlot.cookMaterial.cookTime;

        while (currentCookTime < cookTime)
        {
            // Cập nhật progress bar
            if (cookProgressRadial != null)
            {
                cookProgressRadial.fillAmount = currentCookTime / cookTime;
            }

            currentCookTime += Time.deltaTime;
            yield return null;
        }

        FinishCooking();
    }

    private void FinishCooking()
    {
        // Đảm bảo progress bar đầy
        if (cookProgressRadial != null)
        {
            cookProgressRadial.fillAmount = 1f;
        }

        // Thêm item đã nấu vào inventory
        if (cookSlot.cookMaterial.cookResultItem != null)
        {
            InventoryManager.Instance.AddItem(cookSlot.cookMaterial.cookResultItem, 1);
        }

        // Reset trạng thái nấu
        ResetCooking();

        // Ẩn progress bar sau 1 giây
        StartCoroutine(HideProgressBar());
    }

    private void ResetCooking()
    {
        isCooking = false;
        currentCookTime = 0f;

        // Xóa nguyên liệu khỏi slot
        cookSlot.cookMaterial = null;
        cookSlot.RefreshUI();

        if (cookingCoroutine != null)
        {
            StopCoroutine(cookingCoroutine);
            cookingCoroutine = null;
        }
    }

    private IEnumerator HideProgressBar()
    {
        yield return new WaitForSeconds(1f);

        if (cookProgressRadial != null)
        {
            cookProgressRadial.gameObject.SetActive(false);
        }
    }

}