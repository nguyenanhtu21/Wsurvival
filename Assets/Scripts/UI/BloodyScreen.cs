using UnityEngine;
using UnityEngine.UI;

public class BloodyScreen : MonoBehaviour
{
    public Image bloodyImage;
    public float fadeInSpeed = 5f;
    public float fadeOutSpeed = 2f;
    private float targetAlpha = 0f;

    void Update()
    {
        if (bloodyImage == null) return;

        Color c = bloodyImage.color;
        c.a = Mathf.Lerp(c.a, targetAlpha, 
            (targetAlpha > 0 ? fadeInSpeed : fadeOutSpeed) * Time.deltaTime);
        bloodyImage.color = c;
    }

    public void ShowBlood()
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
