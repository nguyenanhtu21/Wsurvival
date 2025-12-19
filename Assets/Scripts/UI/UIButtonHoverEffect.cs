using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class UIButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Text Settings")]
    public TextMeshProUGUI buttonText;
    public Color normalColor = Color.white;
    public Color hoverColor = Color.yellow;

    [Header("Move Settings")]
    public float moveDistance = 15f;
    public float moveSpeed = 8f;

    private Vector3 originalPos;
    private bool isHovered = false;

    private void Start()
    {
        if (buttonText == null)
            buttonText = GetComponentInChildren<TextMeshProUGUI>();

        originalPos = buttonText.rectTransform.anchoredPosition;
        buttonText.color = normalColor;
    }

    private void Update()
    {
        Vector3 targetPos = originalPos;

        if (isHovered)
            targetPos += new Vector3(moveDistance, 0, 0);

        buttonText.rectTransform.anchoredPosition =
            Vector3.Lerp(buttonText.rectTransform.anchoredPosition, targetPos, Time.unscaledDeltaTime * moveSpeed);

        buttonText.color = Color.Lerp(buttonText.color, isHovered ? hoverColor : normalColor, Time.unscaledDeltaTime * moveSpeed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
    }
}
