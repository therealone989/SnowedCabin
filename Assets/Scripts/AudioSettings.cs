using UnityEngine;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Slider volumeSlider;

    private const string VolumeKey = "MasterVolume";
    private const float DefaultVolume = 1f;
    private void Awake()
    {
        float volume = PlayerPrefs.GetFloat(VolumeKey, DefaultVolume);
        AudioListener.volume = volume;
        volumeSlider.SetValueWithoutNotify(volume);
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat(VolumeKey, volume);
    }

    public void SaveSettings()
    {
        PlayerPrefs.Save();
    }
}