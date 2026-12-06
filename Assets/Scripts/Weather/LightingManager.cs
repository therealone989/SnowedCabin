using UnityEngine;

public class LightingManager : MonoBehaviour
{
    [SerializeField] private DayNightCycle dayNightCycle;
    [SerializeField] private WeatherManager weatherManager;
    [SerializeField] private Light directionalLight;

    [Header("Sun Settings")]
    [SerializeField] private float sunDirection = 170f;

    [SerializeField] private AnimationCurve sunIntensityCurve;

    [SerializeField, Range(0f, 1f)]
    private float stormLightMultiplier = 0.3f;

    [SerializeField] private Gradient sunColorGradient;
    [SerializeField] private Gradient ambientColorGradient;

    [SerializeField, Range(0f, 1f)]
    private float stormAmbientMultiplier = 0.6f;

    [Header("Skybox Settings")]
    [SerializeField] private Material skyboxMaterial;
    [SerializeField] private Gradient skyColorGradient;
    [SerializeField] private Gradient groundColorGradient;
    [SerializeField] private AnimationCurve skyExposureCurve;

    [Header("Fog Settings")]
    [SerializeField] private Gradient fogColorGradient;

    [SerializeField, Range(0f, 1f)]
    private float stormSkyExposureMultiplier = 0.4f;

    [Header("Reflection Settings")]
    [SerializeField] private AnimationCurve reflectionIntensityCurve;

    [SerializeField, Range(0f, 1f)]
    private float stormReflectionMultiplier = 0.3f;
    private void Update()
    {
        UpdateSunRotation();
        UpdateSunIntensity();
        UpdateSunColor();
        UpdateAmbientLighting();
        UpdateEnvironmentReflections();
        UpdateSkybox();
        UpdateFogColor();
    }
    private void UpdateSunRotation()
    {
        float currentHour = dayNightCycle.CurrentHour;
        Quaternion rotation = Quaternion.Euler((currentHour * 15) - 90, sunDirection, 0f);
        directionalLight.transform.rotation = rotation;
    }

    private void UpdateSunIntensity()
    {
        float dayProgress = dayNightCycle.DayProgress;
        float sunIntensity = sunIntensityCurve.Evaluate(dayProgress);
        float weatherMultiplicator = Mathf.Lerp(1f,stormLightMultiplier, weatherManager.WeatherIntensity);
        directionalLight.intensity = sunIntensity * weatherMultiplicator;
    }

    private void UpdateSunColor()
    {
        directionalLight.color = sunColorGradient.Evaluate(dayNightCycle.DayProgress);
    }

    private void UpdateAmbientLighting()
    {
        Color ambientColor = ambientColorGradient.Evaluate(dayNightCycle.DayProgress);
        float weatherMultiplicator = Mathf.Lerp(1f, stormAmbientMultiplier, weatherManager.WeatherIntensity);
        RenderSettings.ambientLight = ambientColor * weatherMultiplicator;
    }

    private void UpdateSkybox()
    {
        float dayProgress = dayNightCycle.DayProgress;
        float skyExposure = skyExposureCurve.Evaluate(dayProgress);
        float weatherMultiplier = Mathf.Lerp(1f,stormSkyExposureMultiplier,weatherManager.WeatherIntensity);
        skyboxMaterial.SetColor("_SkyTint", skyColorGradient.Evaluate(dayProgress));
        skyboxMaterial.SetColor("_GroundColor", groundColorGradient.Evaluate(dayProgress));
        skyboxMaterial.SetColor("_HorizonColor",fogColorGradient.Evaluate(dayProgress));
        skyboxMaterial.SetFloat("_Exposure", skyExposure * weatherMultiplier);
    }

    private void UpdateFogColor()
    {
        Color fogColor = fogColorGradient.Evaluate(dayNightCycle.DayProgress);
        RenderSettings.fogColor = fogColor;
    }
    private void UpdateEnvironmentReflections()
    {
        float currentReflectionIntensity = reflectionIntensityCurve.Evaluate(dayNightCycle.DayProgress);
        float weatherMultiplier = Mathf.Lerp(1f,stormReflectionMultiplier,weatherManager.WeatherIntensity);
        RenderSettings.reflectionIntensity = currentReflectionIntensity * weatherMultiplier;
    }
}
