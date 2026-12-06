using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Time Settings")]
    [SerializeField] private float startHour = 8f;
    [SerializeField] private float endHour = 20f;
    [SerializeField] private float dayDurationInMinutes = 20f;

    [Header("Debug Settings")]
    [SerializeField] private bool debugMode;

    [SerializeField, Range(0f, 1f)]
    private float debugDayProgress;

    private float elapsedTime;
    private float dayProgress;
    private float currentHour;
    private int currentDay = 1;
    public float DayProgress => dayProgress;
    public float CurrentHour => currentHour;

    public int CurrentDay => currentDay;

    private void Awake()
    {
        currentHour = startHour;
    }
    private void Update()
    {
        UpdateTime();
    }
    private void UpdateTime()
    {
        if (debugMode)
        {
            dayProgress = debugDayProgress;
        }
        else
        {
            elapsedTime += Time.deltaTime;

            dayProgress = Mathf.Clamp01(
                elapsedTime / (dayDurationInMinutes * 60f));
        }

        currentHour = Mathf.Lerp(startHour, endHour, dayProgress);
    }
}
