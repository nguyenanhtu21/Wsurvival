using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

public class ProgressUI : MonoBehaviour
{
    public static ProgressUI Instance;

    [Header("UI References")]
    public GameObject panel;
    public Image fillBar;
    public TextMeshProUGUI workingText;
    public TextMeshProUGUI timerText;

    private Coroutine currentRoutine;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (panel != null)
            panel.SetActive(false);
    }

    public void StartProgress(string actionName, float duration, Action onComplete)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = StartCoroutine(ProgressRoutine(actionName, duration, onComplete));
    }

    private IEnumerator ProgressRoutine(string actionName, float duration, Action onComplete)
    {
        if (panel == null) yield break;

        panel.SetActive(true);
        fillBar.fillAmount = 0f;
        workingText.text = actionName;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            fillBar.fillAmount = t;
            timerText.text = $"{(duration - elapsed):F1}s";

            yield return null;
        }

        fillBar.fillAmount = 1f;
        timerText.text = "Done!";
        workingText.text = $"{actionName} completed!";

        yield return new WaitForSeconds(0.7f);

        panel.SetActive(false);
        currentRoutine = null;

        onComplete?.Invoke();
    }

    public void CancelProgress()
    {
        if (currentRoutine != null)
        {
            StopCoroutine(currentRoutine);
            currentRoutine = null;
        }

        if (panel != null)
            panel.SetActive(false);
    }
}
