using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;

public enum UIPanelType
{
    Inventory,
    Crafting,
    Build,
    Loot,
}

[System.Serializable]
public class PanelInfo
{
    public UIPanelType type;
    public GameObject panelObject;
    public Image button;
}

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Panel Management")]
    public List<PanelInfo> panels = new List<PanelInfo>();
    public GameObject featureUI;   // cha của các panel
    public GameObject playerHud;

    [Header("Notification")]
    public CanvasGroup notificationCanvas;
    public TextMeshProUGUI notificationText;
    public RectTransform notificationRect;
    public float fadeSpeed = 5f;
    public float displayTime = 1f;
    public float slideDistance = 50f;
    private Coroutine currentNotification;

    [Header("Button Colors")]
    public Color normalColor = new Color(1, 1, 1, 0.3f);
    public Color selectedColor = Color.white;

    public bool IsOpen { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        featureUI.SetActive(false);
        notificationCanvas.alpha = 0;

        foreach (var p in panels)
            p.panelObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
            ToggleFeatureUI();
    }

    public void ShowNotification(string msg)
    {
        if (currentNotification != null)
            StopCoroutine(currentNotification);

        currentNotification = StartCoroutine(NotificationRoutine(msg));
    }

    private IEnumerator NotificationRoutine(string msg)
    {
        notificationText.text = msg;

        Vector2 startPos = notificationRect.anchoredPosition;
        notificationRect.anchoredPosition = startPos - new Vector2(0, slideDistance);
        notificationCanvas.alpha = 0;

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * fadeSpeed;
            notificationCanvas.alpha = Mathf.Lerp(0, 1, t);
            notificationRect.anchoredPosition = Vector2.Lerp(startPos - new Vector2(0, slideDistance), startPos, t);
            yield return null;
        }

        yield return new WaitForSeconds(displayTime);

        t = 0;
        Vector2 endPos = startPos + new Vector2(0, slideDistance);
        while (t < 1)
        {
            t += Time.deltaTime;
            notificationCanvas.alpha = Mathf.Lerp(1, 0, t);
            notificationRect.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            yield return null;
        }

        notificationCanvas.alpha = 0;
        currentNotification = null;
    }

    public void ShowPanel(UIPanelType type)
    {
        foreach (var p in panels)
        {
            bool isActive = (p.type == type);
            p.panelObject.SetActive(isActive);

            if (p.button != null)
                p.button.color = isActive ? selectedColor : normalColor;
        }

        if (type == UIPanelType.Inventory && LootUI.Instance != null && LootUI.Instance.IsLooting)
            GetPanel(UIPanelType.Loot)?.SetActive(true);
        else
            GetPanel(UIPanelType.Loot)?.SetActive(false);
    }

    public void OnClickInventory()
    {
        ShowPanel(UIPanelType.Inventory);
    }

    public void OnClickCrafting()
    {
        ShowPanel(UIPanelType.Crafting);
    }

    public void OnClickBuild()
    {
        ShowPanel(UIPanelType.Build);
    }


    public void ShowLootPanel(bool show)
    {
        var lootPanel = GetPanel(UIPanelType.Loot);
        var invPanel = GetPanel(UIPanelType.Inventory);

        if (lootPanel == null || invPanel == null)
            return;

        lootPanel.SetActive(show);
        invPanel.SetActive(show);

        if (show && !IsOpen)
            OpenFeatureUI();
        else if (!show && !AnyPanelActive())
            CloseFeatureUI();
    }

    private bool AnyPanelActive()
    {
        foreach (var p in panels)
        {
            if (p.panelObject.activeSelf)
                return true;
        }
        return false;
    }

    private GameObject GetPanel(UIPanelType type)
    {
        return panels.Find(p => p.type == type)?.panelObject;
    }

    public void ToggleFeatureUI()
    {
        if (PauseMenuManager.IsPaused || PlayerStatus.Instance.isDead) return;
        if (IsOpen) CloseFeatureUI();
        else
        {
            OpenFeatureUI();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void OpenFeatureUI()
    {
        ShowPanel(UIPanelType.Inventory);
        featureUI.SetActive(true);
        playerHud.SetActive(false);
        SoundManager.Instance.PlayOpenInventory();
        Cursor.lockState = CursorLockMode.None;
        IsOpen = true;
    }

    public void CloseFeatureUI()
    {
        featureUI.SetActive(false);
        playerHud.SetActive(true);
        IsOpen = false;
    }
}
