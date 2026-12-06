using UnityEngine;
using UnityEngine.Audio;

public class Oven : MonoBehaviour, IInteractable
{
    [SerializeField] private float burnTimePerLog = 30f;

    [SerializeField] private GameObject[] woodLogs;
    // Feuer Partikel? XD
    [SerializeField] AudioClip fireSound;
    [SerializeField] AudioSource audioSource;

    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private PlayerWarmth playerWarmth;

    private int currentLogs = 0;
    private float remainingBurningTime;

    public bool IsBurning => currentLogs > 0;


    private void Update()
    {
        if (!IsBurning) return;

        remainingBurningTime -= Time.deltaTime;

        if(remainingBurningTime <= 0)
        {
            BurnLog();
        }
    }

    public void Interact()
    {
        if (currentLogs >= woodLogs.Length) return;

        if (!playerInventory.RemoveRessource(RessourceType.Wood, 1)) return;

        currentLogs++;

        if(currentLogs == 1)
        {
            remainingBurningTime = burnTimePerLog;
        }

        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        for(int i = 0; i < woodLogs.Length; i++)
        {
            woodLogs[i].SetActive(i < currentLogs);
        }

        if(!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(fireSound);
        }
        // Feuereffekt aktivieren je nach IsBurning

        playerWarmth.SetHeated(IsBurning);
    }

    private void BurnLog()
    {
        currentLogs--;

        if (IsBurning)
        {
            remainingBurningTime += burnTimePerLog;
        }
        else
        {
            audioSource.Stop();
            remainingBurningTime = 0f;
        }

        UpdateVisuals();
    }

    public void Extinguish()
    {
        audioSource.Stop();
        currentLogs = 0;
        remainingBurningTime = 0;
        UpdateVisuals();
    }
}
