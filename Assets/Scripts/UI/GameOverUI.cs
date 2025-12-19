using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    public Image fadePanel;
    public TMP_Text deadText;
    public CanvasGroup buttonGroup;

    public float fadeDuration = 1.5f;

    void Start()
    {
        // Reset alpha
        fadePanel.color = new Color(0, 0, 0, 0);
        deadText.alpha = 0;
        buttonGroup.alpha = 0;
    }

    public void PlayFadeIn()
    {
        StartCoroutine(FadeInRoutine());
    }

    private System.Collections.IEnumerator FadeInRoutine()
    {
        float t = 0;

        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;

            float alpha = t / fadeDuration;

            // Fade panel
            fadePanel.color = new Color(0, 0, 0, alpha);

            // Fade text
            deadText.alpha = alpha;

            yield return null;
        }

        // Show button after fade
        buttonGroup.alpha = 1;
        buttonGroup.interactable = true;
        buttonGroup.blocksRaycasts = true;
    }
}
