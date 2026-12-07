using UnityEngine;

public class CabinInsulation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Repairable[] windows;
    [SerializeField] private WeatherManager weatherManager;

    public float CurrentInsulation => CalculateInsulation();

    public float HeatLeak => CalculateInsulation();
    private float CalculateInsulation()
    {
        if (windows == null || windows.Length == 0)
        {
            return 1f;
        }

        float currentCondition = 0f;
        int validWindows = 0;

        foreach (Repairable window in windows)
        {
            if (window == null)
                continue;

            currentCondition += window.CurrentCondition;
            validWindows++;
        }

        if (validWindows == 0)
            return 1f;

        float overallCondition = currentCondition / validWindows;
        float conditionPercentage = overallCondition / 100f;

        return conditionPercentage;
    }

    private float CalculateHeatLeak()
    {
        float currentHeatLeak = 1f - CurrentInsulation;
        float weatherFactor = Mathf.Lerp(0.25f, 1f, weatherManager.WeatherIntensity);
        float heatLeak = currentHeatLeak * weatherFactor;
        return heatLeak;
    }
}