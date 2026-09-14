using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    [SerializeField] float maxHealth = 100f;
    [SerializeField, Range(0f, 1f)] float halfHealthThreshold = 0.5f;

    public float MaxHealth => maxHealth;
    public float CurrentHealth { get; private set; }
    public float HealthNormalized => CurrentHealth / maxHealth;
    public bool IsDead { get; private set; }

    public event Action<float, float> OnHealthChanged; 
    public event Action OnHalfHealthReached;
    public event Action OnDeath;

    bool _halfHealthTriggered;

    void Awake()
    {
        CurrentHealth = maxHealth;
    }

    /// <summary>
    /// Verringert die aktuelle Lebensenergie um den angegebenen Schadenswert.
    /// Löst bei Bedarf Events für Gesundheitsänderung, Schwellenwert und Tod aus.
    /// </summary>
    /// <param name="amount">Die abzuziehende Schadensmenge. Muss größer als null sein.</param>
    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (!_halfHealthTriggered && HealthNormalized <= halfHealthThreshold)
        {
            _halfHealthTriggered = true;
            OnHalfHealthReached?.Invoke();
        }

        if (CurrentHealth <= 0f && !IsDead)
        {
            IsDead = true;
            OnDeath?.Invoke();
        }
    }
}

