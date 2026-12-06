using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;

    public float CurrentHealth {  get; private set; }

    public bool IsDead => CurrentHealth <= 0f;

    public event Action OnHealthChanged;
    public event Action OnDeath;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(float damageAmount)
    {
        if (damageAmount <= 0f || IsDead) return;

        CurrentHealth = Mathf.Clamp(CurrentHealth - damageAmount, 0f, maxHealth);

        OnHealthChanged?.Invoke();

        if(IsDead)
        {
            OnDeath?.Invoke();
        }
    }

    public void Heal(float healAmount)
    {
        if (healAmount <= 0f || IsDead) return;

        CurrentHealth = Mathf.Clamp(CurrentHealth + healAmount, 0f, maxHealth);

        OnHealthChanged?.Invoke();
    }

    public float GetHealthNormalized()
    {
        return CurrentHealth / maxHealth;
    }
}
