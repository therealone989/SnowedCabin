using UnityEngine;

public class Bed : MonoBehaviour, IInteractable, IInteractionPrompt
{
    [SerializeField] private DayNightCycle dayNightCycle;
    [SerializeField] private SleepManager sleepManager;
    public string InteractionName => "Bed";

    public string InteractionPrompt => dayNightCycle.IsDayFinished
        ? "Sleep"
        : "It's too early to sleep";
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
