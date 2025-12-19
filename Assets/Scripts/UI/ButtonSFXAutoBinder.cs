using UnityEngine;
using UnityEngine.UI;

public class ButtonSFXAutoBinder : MonoBehaviour
{
    private void Awake()
    {
        Button[] allButtons = FindObjectsByType<Button>(FindObjectsSortMode.None);

        foreach (var btn in allButtons)
        {
            btn.onClick.AddListener(() =>
            {
                SoundManager.Instance.PlayClick();
            });
        }
    }
}
