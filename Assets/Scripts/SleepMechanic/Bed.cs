using UnityEngine;

public class Bed : MonoBehaviour, IInteractable
{
    [SerializeField] private DayNightCycle dayNightCycle;
    [SerializeField] private SleepManager sleepManager;
    public void Interact()
    {
        if (dayNightCycle.IsDayFinished)
        {
            sleepManager.StartSleep();
        }
        else
        {
            Debug.Log("Its too early to sleep");
        }
    }
}
