using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HealthBarUI : MonoBehaviour
{
    public Image fillImage;
    public CanvasGroup canvasGroup;

    private Coroutine hideRoutine;

    public void SetHealth(float current, float max)
    {
        if (max <= 0) return;
        fillImage.fillAmount = Mathf.Clamp01(current / max);

        // Hiện thanh máu mỗi khi bị chặt
        Show();

        // Tự ẩn nếu không bị chặt thêm
        if (hideRoutine != null)
            StopCoroutine(hideRoutine);
        hideRoutine = StartCoroutine(HideAfterDelay(2.0f));
    }

    public void Show()
    {
        if (canvasGroup == null) return;
        canvasGroup.alpha = 1;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        if (canvasGroup == null) return;
        canvasGroup.alpha = 0;
        gameObject.SetActive(false);
    }

    private IEnumerator HideAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Hide();
    }
}
