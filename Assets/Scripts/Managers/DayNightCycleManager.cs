using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DayNightCycleManager : MonoBehaviour
{
    public static DayNightCycleManager Instance;
    public Light directionalLight;
    float blenderValue = 0f;
    public float dayDurationInSeconds = 120f;
    [Range(0f, 1f)] public float currentTimeOfDay = 0.35f;
    public float currentHour = 0.0f;
    public float ambientBlend = 0f;
    bool lockNextDayTrigger = false;

    public float maxLightIntensity = 1f;
    public AnimationCurve lightIntensityCurve;

    public Color dayAmbientLight = Color.gray;
    public Color nightAmbientLight = Color.black;

    public TextMeshProUGUI timeUI;
    public TextMeshProUGUI temperatureUI;

    public List<SkyboxTimeMapping> timeMapping;

    private Material currentSkyboxMaterial;
    private int currentSkyboxHour = -1;
    public List<TemperatureByHour> temperatureMapping;
    public float currentTemperature;
    public AnimationCurve ambientLightCurve;
    public bool isNight => currentHour < 6f || currentHour >= 19f;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        if (ambientLightCurve == null)
        {
            ambientLightCurve = new AnimationCurve(
                new Keyframe(0f, 0f),    // 0h - đêm
                new Keyframe(6f, 0f),    // 6h - bình minh
                new Keyframe(7f, 0.3f),  // 7h - sáng
                new Keyframe(8f, 0.8f),  // 8h - sáng rõ
                new Keyframe(12f, 1f),   // 12h - trưa
                new Keyframe(17f, 0.8f), // 17h - chiều
                new Keyframe(18f, 0.3f), // 18h - hoàng hôn
                new Keyframe(19f, 0f),   // 19h - tối
                new Keyframe(24f, 0f)    // 24h - đêm
            );
            ambientLightCurve.preWrapMode = WrapMode.Loop;
            ambientLightCurve.postWrapMode = WrapMode.Loop;
        }
    }

    void Update()
    {
        currentTimeOfDay += Time.deltaTime / dayDurationInSeconds;
        currentTimeOfDay %= 1f;

        currentHour = currentTimeOfDay * 24f;
        int hours = Mathf.FloorToInt(currentHour);
        int minutes = Mathf.FloorToInt((currentHour - hours) * 60f);

        timeUI.text = $"{hours:00}:{minutes:00}";
        temperatureUI.text = $"{currentTemperature} ºC";

        directionalLight.transform.rotation = Quaternion.Euler(
            new Vector3((currentTimeOfDay * 360f) - 90f, 170f, 0f));

        float intensityMultiplier = ambientLightCurve.Evaluate(currentHour);

        directionalLight.intensity = intensityMultiplier * maxLightIntensity;

        ambientBlend = intensityMultiplier;
        RenderSettings.ambientLight = Color.Lerp(nightAmbientLight, dayAmbientLight, ambientBlend);

        UpdateSkybox();
        UpdateTemperature();
        PlayerStatus.Instance.UpdateTemperatureEffects(currentTemperature);
    }

    private void UpdateSkybox()
    {
        Material targetSkybox = null;
        int targetHour = -1;

        foreach (SkyboxTimeMapping mapping in timeMapping)
        {
            if (Mathf.FloorToInt(currentHour) == mapping.hour)
            {
                targetSkybox = mapping.skyboxMaterial;
                targetHour = mapping.hour;
                break;
            }
        }

        if (targetHour != currentSkyboxHour)
        {
            blenderValue = 0f;
            currentSkyboxHour = targetHour;
        }

        // Xử lý transition cho skybox
        if (targetSkybox != null)
        {
            if (targetSkybox.shader.name == "Custom/SkyboxTransition")
            {
                blenderValue += Time.deltaTime;
                blenderValue = Mathf.Clamp01(blenderValue);
                targetSkybox.SetFloat("_TransitionFactor", blenderValue);
            }

            RenderSettings.skybox = targetSkybox;
            currentSkyboxMaterial = targetSkybox;
        }

        // Trigger next day
        if (currentHour >= 0 && currentHour < 0.1f && !lockNextDayTrigger)
        {
            TimeManager.Instance.TriggerNextDay();
            lockNextDayTrigger = true;
        }
        else if (currentHour >= 0.1f)
        {
            lockNextDayTrigger = false;
        }
    }

    private void UpdateTemperature()
    {
        int hour = Mathf.FloorToInt(currentHour);

        foreach (var t in temperatureMapping)
        {
            if (t.hour == hour)
            {
                currentTemperature = t.temperature;
                return;
            }
        }
    }


    // Thêm method để debug và điều chỉnh
    void OnValidate()
    {
        if (ambientLightCurve == null)
        {
            ambientLightCurve = new AnimationCurve(
                new Keyframe(0f, 0f),
                new Keyframe(6f, 0f),
                new Keyframe(7f, 0.3f),
                new Keyframe(8f, 0.8f),
                new Keyframe(12f, 1f),
                new Keyframe(17f, 0.8f),
                new Keyframe(18f, 0.3f),
                new Keyframe(19f, 0f),
                new Keyframe(24f, 0f)
            );
        }
    }
}

[Serializable]
public class SkyboxTimeMapping
{
    public string phaseName;
    public int hour; // 0-23
    public Material skyboxMaterial;
}

[Serializable]
public class TemperatureByHour
{
    public int hour;     // 0–23
    public float temperature;
}