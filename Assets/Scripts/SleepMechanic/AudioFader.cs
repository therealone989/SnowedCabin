using System.Collections;
using UnityEngine;

public class AudioFader : MonoBehaviour
{
    public IEnumerator FadeTo(float targetVolume, float duration)
    {
        float startVolume = AudioListener.volume;
        float elapsedTime = 0f;
        while (elapsedTime < duration) 
        {
            elapsedTime += Time.unscaledDeltaTime;
            AudioListener.volume = Mathf.Lerp(startVolume, targetVolume, elapsedTime / duration);
            yield return null;
        }
        AudioListener.volume = targetVolume;
    }
}
