using UnityEngine;
using System;
using System.Collections.Generic;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance;

    private List<BuildTask> activeBuildTasks = new List<BuildTask>();
    private List<CompletedBuilding> completedBuildings = new List<CompletedBuilding>();
    public List<PlacedBuilding> placedBuildings = new List<PlacedBuilding>();

    public event Action OnBuildListChanged;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Update()
    {
        for (int i = activeBuildTasks.Count - 1; i >= 0; i--)
        {
            var task = activeBuildTasks[i];
            task.UpdateTask(Time.deltaTime);

            if (task.isCompleted)
            {
                CompleteTask(task);
            }
        }
    }

    public void StartBuild(BuildingRecipe recipe)
    {
        if (recipe == null) return;

        var newTask = new BuildTask(recipe);
        activeBuildTasks.Add(newTask);

        Debug.Log($"Bắt đầu xây: {recipe.displayName} ({recipe.buildTime}s)");

        OnBuildListChanged?.Invoke();
    }

    private void CompleteTask(BuildTask task)
    {
        if (task == null) return;

        activeBuildTasks.Remove(task);
        CompletedBuilding completed = new CompletedBuilding(task.recipe);
        completedBuildings.Add(completed);
        OnBuildListChanged?.Invoke();
    }

    public void RegisterPlacedBuilding(CompletedBuilding completedBuilding, Vector3 pos, Quaternion rot)
    {
        if (completedBuilding.recipe.name == null) return;

        placedBuildings.Add(new PlacedBuilding(completedBuilding.recipe.name, pos, rot));

        // Gỡ khỏi danh sách completed
        completedBuildings.Remove(completedBuilding);

        OnBuildListChanged?.Invoke();
    }

    public List<PlacedBuilding> GetPlacedBuildings() => placedBuildings;

    public void RestorePlacedBuildings(BuildingDatabase db)
    {
        foreach (var data in placedBuildings)
        {
            var recipe = db.recipes.Find(r => r.name == data.recipeName);
            if (recipe != null && recipe.buildPrefab != null)
            {
                Instantiate(recipe.buildPrefab, data.position, data.rotation);
            }
        }
    }

    public IReadOnlyList<BuildTask> GetActiveBuildTasks() => activeBuildTasks;
    public IReadOnlyList<CompletedBuilding> GetCompletedBuildings() => completedBuildings;
}
