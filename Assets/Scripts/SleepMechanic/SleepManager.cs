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
    [SerializeField] private CabinInsulation cabinInsulation;
    [Header("Sleep Settings")]
    [SerializeField] private float fadeDuration = 2f;
    [SerializeField] private float sleepDuration = 1f;

    [Header("Warmth Recovery")]
    [SerializeField] private float heatedSleepRecovery = 100f;
    [SerializeField] private float coldSleepRecovery = 25f;
    [SerializeField, Range(0f, 1f)]
    private float minSleepRecoveryMultiplier = 0.2f;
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

    private void RestoreWarmth(bool wasOvenBurning, float heatLeak)
    {
        float recoveryMultiplier = Mathf.Lerp(1f, minSleepRecoveryMultiplier, heatLeak);
        if (wasOvenBurning)
        {
            playerWarmth.ChangeWarmth(heatedSleepRecovery * recoveryMultiplier);
        }
        else
        {
            playerWarmth.ChangeWarmth(coldSleepRecovery * recoveryMultiplier);
        }
    }

    private IEnumerator SleepRoutine()
    {
        bool wasOvenBurning = oven.IsBurning;
        float heatLeak = cabinInsulation.HeatLeak;
        isSleeping = true;
        dayNightCycle.SetPaused(true);
        playerWarmth.SetPaused(true);
        SetPlayerControls(false);

        float originalVolume = AudioListener.volume;

        Coroutine audioFade = StartCoroutine(audioFader.FadeTo(0f, fadeDuration));

        yield return screenFader.FadeTo(1f, fadeDuration);
        yield return audioFade;

        dayNightCycle.NextDay();
        RestoreWarmth(wasOvenBurning, heatLeak);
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
