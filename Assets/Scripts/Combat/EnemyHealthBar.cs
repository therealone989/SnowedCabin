using System;
using UnityEngine;
using UnityEngine.UI;
public class EnemyHealthBar : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyHealth enemyHealthM;
    [SerializeField] private GameObject healthBarCanvas;
    [SerializeField] private Image currentHealthFill;
    [SerializeField] private Image delayedHealthFill;

    [Header("Settings")] [SerializeField] private float damageDelay = 0.4f;
    [SerializeField] private float lerpSpeed = 5f;
    
    private Camera playerCamera;
    private float targetFill = 1f;
    private float delayTimer;

    private void Awake()
    {
        playerCamera = Camera.main;
        currentHealthFill.fillAmount = 1f;
        delayedHealthFill.fillAmount = 1f;
        healthBarCanvas.SetActive(false);
    }

    private void OnEnable()
    {
        enemyHealthM.OnHealthChanged += UpdateHealthBar;
    }

    private void OnDisable()
    {
        enemyHealthM.OnHealthChanged -= UpdateHealthBar;
    }

    private void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        targetFill = currentHealth / maxHealth;
        healthBarCanvas.SetActive(true);
        currentHealthFill.fillAmount = targetFill;
        delayTimer = damageDelay;
    }

    private void Update()
    {
        if (!healthBarCanvas.activeSelf)
        {
            return;
        }

        if (delayTimer > 0f)
        {
            delayTimer -= Time.deltaTime;
            return;
        }
        delayedHealthFill.fillAmount = Mathf.Lerp(delayedHealthFill.fillAmount, targetFill, lerpSpeed * Time.deltaTime);

        if (Mathf.Abs(delayedHealthFill.fillAmount - targetFill) < 0.001f)
        {
            delayedHealthFill.fillAmount = targetFill;
        }
    }

    private void LateUpdate()
    {
        if (!healthBarCanvas.activeSelf || playerCamera == null)
        {
            return;
        }
        healthBarCanvas.transform.rotation = playerCamera.transform.rotation;
    }
}
