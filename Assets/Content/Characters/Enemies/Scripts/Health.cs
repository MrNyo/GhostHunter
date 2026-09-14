using UnityEngine;
using System;
using System.Collections;

public class Health : MonoBehaviour
{
    [SerializeField] float maxHealth = 100f;

    public float MaxHealth => maxHealth;
    public float CurrentHealth { get; private set; }
    public float HealthNormalized => CurrentHealth / maxHealth;
    public bool IsDead { get; private set; }

    bool _halfHealthTriggered;

    void Awake()
    {
        CurrentHealth = maxHealth;
        
    }

    /// <summary>
    /// Verringert die aktuelle Lebensenergie um den angegebenen Schadenswert und
    /// löst bei keinem Leben Todes-Animation aus und startet Coroutine.
    /// </summary>
    /// <param name="amount">Die abzuziehende Schadensmenge. Muss größer als null sein.</param>
    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);

        if (CurrentHealth <= 0f && !IsDead)
        {
            GetComponent<Animator>().SetTrigger("Death");
            StartCoroutine(Death());
        }
    }
    
    /// <summary>
    /// Zerstört Self nach 3 Sekunden
    /// </summary>
    IEnumerator Death()
    {
        yield return new WaitForSeconds(3f);
        Destroy(this.gameObject);;
        
    }
}

