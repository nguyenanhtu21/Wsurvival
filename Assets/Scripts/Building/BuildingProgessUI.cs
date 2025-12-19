using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BuildingProgressUI : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI nameTMP;
    public Image progressFill;

    private BuildTask task;

    public void Bind(BuildTask taskData)
    {
        task = taskData;
        icon.sprite = task.recipe.displayImage;
        nameTMP.text = task.recipe.displayName;
    }

    private void Update()
    {
        if (task != null)
        {
            progressFill.fillAmount = task.ProgressPercent;
        }
    }
}
