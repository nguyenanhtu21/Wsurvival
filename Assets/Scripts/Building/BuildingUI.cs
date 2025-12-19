using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class BuildingUI : MonoBehaviour
{
    public static BuildingUI Instance { get; private set; }

    [Header("Tab Buttons")]
    public Button recipesTabButton;
    public Button inProgressTabButton;
    public Button completedTabButton;

    [Header("Tab Colors")]
    public Color normalColor = Color.white;
    public Color selectedColor = new Color(1f, 0.85f, 0f);

    [Header("Tab Panels")]
    public GameObject recipesTab;
    public GameObject inProgressTab;
    public GameObject completedTab;
    private List<Button> allTabs = new List<Button>();

    [Header("Recipe Grid")]
    public Transform recipeGridParent;
    public GameObject buildingRecipePrefab;

    [Header("Progress List")]
    public Transform inProgressParent;
    public GameObject inProgressPrefab; // UI hiển thị công trình đang xây

    [Header("Completed List")]
    public Transform completedParent;
    public GameObject completedPrefab; // UI hiển thị công trình đã hoàn thành

    [Header("Data")]
    public BuildingDatabase buildingDatabase;
    [Header("Popup References")]
    public BuildingPopupUI popupUI;


    public enum BuildTabType
    {
        Recipes,
        InProgress,
        Completed
    }


    private BuildTabType currentTab = BuildTabType.Recipes;
    private List<GameObject> spawnedRecipeEntries = new List<GameObject>();
    private List<GameObject> spawnedProgressEntries = new List<GameObject>();
    private List<GameObject> spawnedCompletedEntries = new List<GameObject>();


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        allTabs = new List<Button> { recipesTabButton, inProgressTabButton, completedTabButton };
        BuildManager.Instance.OnBuildListChanged += () =>
        {
            if (currentTab == BuildTabType.InProgress)
                LoadInProgress();
            else if (currentTab == BuildTabType.Completed)
                LoadCompleted();
        };
        // Gán listener cho các nút tab
        recipesTabButton.onClick.AddListener(() => SwitchTab(BuildTabType.Recipes));
        inProgressTabButton.onClick.AddListener(() => SwitchTab(BuildTabType.InProgress));
        completedTabButton.onClick.AddListener(() => SwitchTab(BuildTabType.Completed));

        SwitchTab(BuildTabType.Recipes);
    }

    public void SwitchTab(BuildTabType tab)
    {
        currentTab = tab;
        HighlightTab(tab);
        recipesTab.SetActive(tab == BuildTabType.Recipes);
        inProgressTab.SetActive(tab == BuildTabType.InProgress);
        completedTab.SetActive(tab == BuildTabType.Completed);
        RefreshTabContent(tab);
    }

    void HighlightTab(BuildTabType type)
    {
        foreach (var btn in allTabs)
        {
            var img = btn.GetComponent<Image>();
            if (img != null)
                img.color = normalColor;
        }

        var activeButton = GetButtonByType(type);
        if (activeButton != null)
        {
            var img = activeButton.GetComponent<Image>();
            if (img != null)
                img.color = selectedColor;
        }
    }

    Button GetButtonByType(BuildTabType type)
    {
        switch (type)
        {
            case BuildTabType.Recipes: return recipesTabButton;
            case BuildTabType.InProgress: return inProgressTabButton;
            case BuildTabType.Completed: return completedTabButton;
        }
        return null;
    }

    private void RefreshTabContent(BuildTabType tab)
    {
        switch (tab)
        {
            case BuildTabType.Recipes:
                LoadRecipes();
                break;
            case BuildTabType.InProgress:
                LoadInProgress();
                break;
            case BuildTabType.Completed:
                LoadCompleted();
                break;
        }
    }

    private void LoadRecipes()
    {
        ClearList(spawnedRecipeEntries);

        foreach (var recipe in buildingDatabase.recipes)
        {
            var slot = Instantiate(buildingRecipePrefab, recipeGridParent);
            spawnedRecipeEntries.Add(slot);

            var ui = slot.GetComponent<BuidingRecipeUI>();
            ui.SetRecipe(recipe);
        }
    }

    private void LoadInProgress()
    {
        ClearList(spawnedProgressEntries);

        foreach (var task in BuildManager.Instance.GetActiveBuildTasks())
        {
            var entry = Instantiate(inProgressPrefab, inProgressParent);
            spawnedProgressEntries.Add(entry);

            var ui = entry.GetComponent<BuildingProgressUI>();
            ui.Bind(task);
        }
    }

    private void LoadCompleted()
    {
        ClearList(spawnedCompletedEntries);

        foreach (var building in BuildManager.Instance.GetCompletedBuildings())
        {
            var entry = Instantiate(completedPrefab, completedParent);
            spawnedCompletedEntries.Add(entry);

            var ui = entry.GetComponent<CompletedBuildingUI>();
            ui.Bind(building);
        }
    }

    private void ClearList(List<GameObject> list)
    {
        foreach (var go in list)
            Destroy(go);
        list.Clear();
    }
}
