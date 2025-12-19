using System.Collections;
using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    public static PlayerStatus Instance { get; private set; }

    [Header("Stats")]
    public float maxHealth = 100f;
    public float maxHunger = 100f;
    public float maxThirst = 100f;
    public float maxStamina = 100f;
    public float maxCold = 100f;
    public float maxFatigue = 100f;

    [Header("Current Values")]
    public float health;
    public float hunger;
    public float thirst;
    public float stamina;
    public float cold;
    public float fatigue;

    [Header("Tốc độ thay đổi chỉ số")]
    public float hungerDecay = 0.05f;
    public float thirstDecay = 0.1f;
    public float coldIncrease = 0.5f;

    [Header("Stamina Settings")]
    public float staminaDecayRate = 20f;
    public float staminaRegenRate = 5f;
    public float staminaRegenDelay = 2f;
    private float lastSprintTime;

    [Header("Status States")]
    public bool isCold;
    public bool isHeatExhausted;
    public bool isDead = false;

    [Header("Temperature Effects")]
    public float coldGainRate = 3f;
    public float fatigueGainRate = 3f;
    public float coldDamagePerSecond = 0.5f;
    public Sprite coldIcon;
    public Sprite fatigueIcon;
    bool hasShownColdNotification = false;
    bool hasShownFatigueNotification = false;
    public BloodyScreen bloodyScreen;
    public HealScreen healScreen;
    public Camera playerCamera;
    public Animator cameraAnimator;



    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        cameraAnimator = playerCamera.GetComponent<Animator>();
        health = maxHealth;
        hunger = maxHunger;
        thirst = maxThirst;
        stamina = maxStamina;
        cold = 0;
        fatigue = 0;
    }

    private void Update()
    {
        HandleHungerThirst();
        HandleStamina();
        CheckNearbyHeatSources();
    }

    private void HandleHungerThirst()
    {
        hunger = Mathf.Max(0, hunger - hungerDecay * Time.deltaTime);
        thirst = Mathf.Max(0, thirst - thirstDecay * Time.deltaTime);

        if (hunger <= 10 || thirst <= 10)
        {
            health = Mathf.Max(0, health - 0.5f * Time.deltaTime);
        }
    }

    private void HandleStamina()
    {
        if (Time.time - lastSprintTime >= staminaRegenDelay)
        {
            stamina = Mathf.Min(maxStamina, stamina + staminaRegenRate * Time.deltaTime);
        }
    }

    public bool ConsumeStamina()
    {
        if (stamina > 0)
        {
            stamina = Mathf.Max(0, stamina - staminaDecayRate * Time.deltaTime);
            lastSprintTime = Time.time;
            return true;
        }
        else
        {
            return false;
        }
    }

    public void TakeDamage(float amount)
    {
        if (health > 0)
        {
            health = Mathf.Max(0, health - amount);
            bloodyScreen.ShowBlood();
            SoundManager.Instance.PlayPlayerHurt();
        }
        else
        {
            Die();
        }
    }

    public void Eat(float hungerGain, float thirstGain = 0)
    {
        SoundManager.Instance.PlayEat();
        hunger = Mathf.Min(maxHunger, hunger + hungerGain);
        thirst = Mathf.Min(maxThirst, thirst + thirstGain);
    }

    public void Drink(float thirstGain)
    {
        thirst = Mathf.Min(maxThirst, thirst + thirstGain);
    }

    public void Heal(float amount)
    {
        healScreen.Show();
        health = Mathf.Min(maxHealth, health + amount);
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        SoundManager.Instance.PlayPlayerDeath();
        cameraAnimator.SetTrigger("Die");
        StartCoroutine(DelayGameOver());
    }

    private IEnumerator DelayGameOver()
    {
        yield return new WaitForSecondsRealtime(2f); // Delay 2 giây
        GameManager.Instance.ShowGameOver();
    }

    public void UpdateTemperatureEffects(float temp)
    {
        if (temp < 20f)
        {
            cold += coldGainRate * Time.deltaTime;
            cold = Mathf.Min(maxCold, cold);
        }
        else
        {
            cold = Mathf.Max(0, cold - 5f * Time.deltaTime);
        }

        if (temp > 35f)
        {
            fatigue += fatigueGainRate * Time.deltaTime;
            fatigue = Mathf.Min(maxFatigue, fatigue);
        }
        else
        {
            fatigue = Mathf.Max(0, fatigue - 5f * Time.deltaTime);
        }

        if (cold >= maxCold)
        {
            isCold = true;
            if (!hasShownColdNotification)
            {
                NotificationUI.Instance.Show(coldIcon, "Cold", !isCold);
                hasShownColdNotification = true;
            }
        }
        else if (cold <= 5f)
            isCold = false;

        if (fatigue >= maxFatigue)
        {
            isHeatExhausted = true;
            if (!hasShownFatigueNotification)
            {
                NotificationUI.Instance.Show(fatigueIcon, "Fatigue", !isHeatExhausted);
                hasShownFatigueNotification = true;
            }
        }
        else if (fatigue <= 5f)
            isHeatExhausted = false;

        ApplyDebuffEffects();
    }

    private void ApplyDebuffEffects()
    {
        if (isCold)
        {
            health = Mathf.Max(0, health - coldDamagePerSecond * Time.deltaTime);
        }

        if (isHeatExhausted)
        {
            staminaDecayRate = 40f;
        }
        else
        {
            staminaDecayRate = 20f;
        }
    }

    private void CheckNearbyHeatSources()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, 6f);

        foreach (var hit in hits)
        {
            HeatSource heat = hit.GetComponent<HeatSource>();
            if (heat != null && heat.isActive)
            {
                cold = Mathf.Max(0, cold - heat.warmAmount * Time.deltaTime);

                if (isCold && cold <= 0)
                {
                    isCold = false;
                }

                break;
            }
        }
    }

}
