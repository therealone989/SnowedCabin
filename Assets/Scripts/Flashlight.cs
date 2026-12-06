using UnityEngine;
using UnityEngine.InputSystem;

public class Flashlight : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Light flashLight;
    [SerializeField] private InputActionReference flashlightReference;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip toggleSound;
    private void Awake()
    {
        flashLight.enabled = false;
    }

    private void OnEnable()
    {
        flashlightReference.action.Enable();
    }

    private void OnDisable()
    {
        flashlightReference.action.Disable();
        flashLight.enabled = false;
    }

    private void Update()
    {
        if (flashlightReference.action.WasPressedThisFrame())
        {
            ToggleFlashlight();
        }
    }

    private void ToggleFlashlight()
    {
        flashLight.enabled = !flashLight.enabled;
        audioSource.PlayOneShot(toggleSound);
    }
}
