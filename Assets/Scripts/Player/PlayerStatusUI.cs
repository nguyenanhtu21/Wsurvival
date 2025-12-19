using UnityEngine;
using UnityEngine.UI;

public class PlayerStatusUI : MonoBehaviour
{
    [Header("UI References")]
    public Image healthFill;
    public Image hungerFill;
    public Image thirstFill;
    public Image staminaFill;
    public Image coldFill;
    public Image fatigueFill;

    private void Update()
    {
        if (PlayerStatus.Instance == null) return;

        // Cập nhật tỷ lệ
        float healthPercent = PlayerStatus.Instance.health / PlayerStatus.Instance.maxHealth;
        float hungerPercent = PlayerStatus.Instance.hunger / PlayerStatus.Instance.maxHunger;
        float thirstPercent = PlayerStatus.Instance.thirst / PlayerStatus.Instance.maxThirst;
        float staminaPercent = PlayerStatus.Instance.stamina / PlayerStatus.Instance.maxStamina;
        float coldPercent = PlayerStatus.Instance.cold / PlayerStatus.Instance.maxCold;
        float fatiguePercent = PlayerStatus.Instance.fatigue / PlayerStatus.Instance.maxFatigue;

        // Gán cho UI
        healthFill.fillAmount = Mathf.Lerp(healthFill.fillAmount, healthPercent, Time.deltaTime * 8f);
        hungerFill.fillAmount = Mathf.Lerp(hungerFill.fillAmount, hungerPercent, Time.deltaTime * 8f);
        thirstFill.fillAmount = Mathf.Lerp(thirstFill.fillAmount, thirstPercent, Time.deltaTime * 8f);
        staminaFill.fillAmount = Mathf.Lerp(staminaFill.fillAmount, staminaPercent, Time.deltaTime * 8f);
        coldFill.fillAmount = Mathf.Lerp(coldFill.fillAmount, coldPercent, Time.deltaTime * 8f);
        fatigueFill.fillAmount = Mathf.Lerp(fatigueFill.fillAmount, fatiguePercent, Time.deltaTime * 8f);
    }
}
