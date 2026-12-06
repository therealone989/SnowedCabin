using System.Collections;
using UnityEngine;

public class SleepManager : MonoBehaviour
{
    [Header ("References")]
    [SerializeField] private DayNightCycle dayNightCycle;
    [SerializeField] private ScreenFader screenFader;
    [SerializeField] private AudioFader audioFader;
    [SerializeField] private MonoBehaviour[] playerControlScripts;
    [SerializeField] private PlayerWarmth playerWarmth;
    [SerializeField] private Oven oven;

    [Header("Sleep Settings")]
    [SerializeField] private float fadeDuration = 2f;
    [SerializeField] private float sleepDuration = 1f;

    [Header("Warmth Recovery")]
    [SerializeField] private float heatedSleepRecovery = 100f;
    [SerializeField] private float coldSleepRecovery = 25f;

    private bool isSleeping;

    public bool IsSleeping => isSleeping;

    public void StartSleep()
    {
        if(isSleeping || !dayNightCycle.IsDayFinished)
        {
            return;
        }
        StartCoroutine(SleepRoutine());
    }

    private void SetPlayerControls(bool enabled)
    {
        foreach (MonoBehaviour script in playerControlScripts)
        {
            if (script != null)
            {
                script.enabled = enabled;
            }
        }
    }

    private void RestoreWarmth(bool wasOvenBurning)
    {
        if (wasOvenBurning)
        {
            playerWarmth.ChangeWarmth(heatedSleepRecovery);
        }
        else
        {
            playerWarmth.ChangeWarmth(coldSleepRecovery);
        }
    }

    private IEnumerator SleepRoutine()
    {
        bool wasOvenBurning = oven.IsBurning;
        isSleeping = true;
        dayNightCycle.SetPaused(true);
        playerWarmth.SetPaused(true);
        SetPlayerControls(false);

        float originalVolume = AudioListener.volume;

        Coroutine audioFade = StartCoroutine(audioFader.FadeTo(0f, fadeDuration));

        yield return screenFader.FadeTo(1f, fadeDuration);
        yield return audioFade;

        dayNightCycle.NextDay();
        RestoreWarmth(wasOvenBurning);
        oven.Extinguish();
        yield return new WaitForSecondsRealtime(sleepDuration);

        audioFade = StartCoroutine(audioFader.FadeTo(originalVolume, fadeDuration));

        yield return screenFader.FadeTo(0f, fadeDuration);
        yield return audioFade;

        isSleeping = false;
        SetPlayerControls(true);
        dayNightCycle.SetPaused(false);
        playerWarmth.SetPaused(false);
    }
}
