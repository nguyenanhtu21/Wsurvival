using UnityEngine;

[System.Serializable]
public class BuildTask
{
    public BuildingRecipe recipe;
    public float buildTime;
    public float elapsed;
    public bool isCompleted;

    public float ProgressPercent => Mathf.Clamp01(elapsed / buildTime);

    public BuildTask(BuildingRecipe recipe)
    {
        this.recipe = recipe;
        this.buildTime = recipe.buildTime;
        this.elapsed = 0f;
        this.isCompleted = false;
    }

    public void UpdateTask(float deltaTime)
    {
        if (isCompleted) return;

        elapsed += deltaTime;
        if (elapsed >= buildTime)
        {
            elapsed = buildTime;
            isCompleted = true;
        }
    }
}
