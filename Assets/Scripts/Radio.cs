using System;
using UnityEngine;

[RequireComponent(typeof(Repairable))]
[RequireComponent(typeof(AudioSource))]
public class Radio : MonoBehaviour, IInteractable, IInteractionPrompt
{
    [Header("Music Settings")]
    [SerializeField] private AudioClip[] songs;

    private AudioSource audioSource;
    private Repairable repairable;

    private int currentSongIndex = 0;
    private bool isOn;

    public string InteractionName => "Radio";
    public string InteractionPrompt => isOn ? "Turn off" : "Turn on";
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        repairable = GetComponent<Repairable>();
    }

    private void Update()
    {
        if (isOn && !audioSource.isPlaying)
        {
            PlayNextSong();
        }    
    }

    public void Interact()
    {
        if (!repairable.IsFullyRepaired)
        {
            return;
        }

        if (isOn)
        {
            TurnOff();
        }
        else
        {
            TurnOn();
        }
    }

    private void TurnOn()
    {
        if (songs != null && songs.Length > 0)
        {
            isOn = true;
            PlayCurrentSong();
        }
    }

    private void TurnOff()
    {
        isOn = false;
        audioSource.Stop();
    }

    private void PlayCurrentSong()
    {
        audioSource.clip = songs[currentSongIndex];
        audioSource.Play();
    }

    private void PlayNextSong()
    {
        currentSongIndex++;
        if (currentSongIndex >= songs.Length)
        {
            currentSongIndex = 0;
        }
        PlayCurrentSong();
    }
}