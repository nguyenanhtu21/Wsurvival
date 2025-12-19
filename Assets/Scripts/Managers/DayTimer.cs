using UnityEngine;
using System;

public class DayTimer : MonoBehaviour
{
    public float totalPlayTime = 0f;

    public static DayTimer Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (Time.timeScale > 0)
        {
            totalPlayTime += Time.deltaTime;
        }
    }

    public string GetFormattedPlaytime()
    {
        TimeSpan t = TimeSpan.FromSeconds(totalPlayTime);

        if (t.Hours > 0)
            return $"{t.Hours}h {t.Minutes}m {t.Seconds}s";

        if (t.Minutes > 0)
            return $"{t.Minutes}m {t.Seconds}s";

        return $"{t.Seconds}s";
    }

    public string GetFormattedHHMMSS()
    {
        TimeSpan t = TimeSpan.FromSeconds(totalPlayTime);
        return $"{t.Hours:D2}:{t.Minutes:D2}:{t.Seconds:D2}";
    }
}
