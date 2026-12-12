using System.Collections;
using UnityEngine;
using TMPro;

public class PartProgressUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private PlayerInventory playerInventory;
    [Header("Settings")]
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private float displayDuration = 3f;
    [SerializeField] private int maxParts = 3;

    private void Awake()
    {
        canvasGroup.alpha = 0f;
    }
    private void OnEnable()
    {
        playerInventory.OnPartCollected += OnPartCollected;
    }

    private void OnDisable()
    {
        playerInventory.OnPartCollected -= OnPartCollected;
    }
    public void ShowPartProgress(int currentParts, int maxParts)
    {
        StopAllCoroutines();
        progressText.text = $"Parts collected: {currentParts}/{maxParts}";
        StartCoroutine(ShowPopup());
    }
    
    private IEnumerator ShowPopup()
    {
        float elapsedTime = 0f;
        canvasGroup.alpha = 0f;

        // Fade-in
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);

            yield return null;
        }

        canvasGroup.alpha = 1f;
        
        yield return new WaitForSeconds(displayDuration);

        // Timer zurücksetzen
        elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);

            yield return null;
        }
        
        canvasGroup.alpha = 0f;
    }
    
    private void OnPartCollected(int currentParts)
    {
        ShowPartProgress(currentParts, maxParts);
    }
}