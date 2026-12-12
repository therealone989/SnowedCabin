using UnityEngine;
using System;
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
    private bool isPaused;
    public float DayProgress => dayProgress;
    public float CurrentHour => currentHour;

    public int CurrentDay => currentDay;

    public bool IsDayFinished => dayProgress >= 1f;
    
    public event Action OnNewDay;

    private void Awake()
    {
        currentHour = startHour;
    }
    private void Update()
    {
        if (isPaused)
        {
            return;
        }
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
    public void NextDay()
    {
        currentDay++;
        elapsedTime = 0f;
        dayProgress = 0f;
        currentHour = startHour;
        OnNewDay?.Invoke();
    }
    public void SetPaused(bool paused)
    {
        isPaused = paused;
    }
}
