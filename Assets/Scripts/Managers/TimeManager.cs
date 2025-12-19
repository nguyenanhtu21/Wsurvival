using TMPro;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;

    public int dayInGame = 1;
    public TextMeshProUGUI dayUI;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void TriggerNextDay()
    {
        dayInGame += 1;
        dayUI.text = $"Day #{dayInGame}";
    }

}
