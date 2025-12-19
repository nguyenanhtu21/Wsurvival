using UnityEngine;
using UnityEngine.UI;

public class HealScreen : MonoBehaviour
{
    public Image healImage;
    public float fadeInSpeed = 5f;
    public float fadeOutSpeed = 2f;
    private float targetAlpha = 0f;

    void Update()
    {
        if (healImage == null) return;

        Color c = healImage.color;
        c.a = Mathf.Lerp(c.a, targetAlpha, 
            (targetAlpha > 0 ? fadeInSpeed : fadeOutSpeed) * Time.deltaTime);
        healImage.color = c;
    }

    public void Show()
    {
        targetAlpha = 1f;        
        CancelInvoke(nameof(Hide));
        Invoke(nameof(Hide), 0.15f); 
    }

    private void Hide()
    {
        targetAlpha = 0f;
    }
}
