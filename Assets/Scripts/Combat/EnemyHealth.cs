using UnityEngine;
using System;
public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;
    public float MaxHealth  => maxHealth;
    [Header("Death Settings")]
    [SerializeField] private ParticleSystem deathEffect;
    public float CurrentHealth { get; private set; }
    public event Action <float, float> OnHealthChanged;
    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (amount <= 0f || CurrentHealth <= 0f) return;

        CurrentHealth = Mathf.Max(
            0f, CurrentHealth - amount
        );
        
        CurrentHealth = Mathf.Max(0f,CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        Debug.Log("Enemy Health: " + CurrentHealth);

        if (CurrentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}