using TMPro;
using UnityEngine;

public class TimeUI : MonoBehaviour
{
    [SerializeField] private DayNightCycle dayNightCycle;
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private TMP_Text timeText;

    private void Update()
    {
        UpdateTimeUI();
    }

    private void UpdateTimeUI()
    {
        float currentHour = dayNightCycle.CurrentHour;
        int hours = Mathf.FloorToInt(currentHour);
        int minutes = Mathf.FloorToInt((currentHour - hours) * 60f);
        timeText.text = $"{hours:00}:{minutes:00}";
        dayText.text = $"Tag {dayNightCycle.CurrentDay}";
    }
}
