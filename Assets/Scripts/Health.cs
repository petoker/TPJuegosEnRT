using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public int maxHealth = 1;
    private int currentHealth;
    private bool isDead;

    [Header("Comportamiento")]
    [Tooltip("Si es false, el objeto no se destruye al morir (permite dejar el cuerpo/cadaver)")]
    public bool destroyOnDeath = true;

    [Header("Eventos")]
    public UnityEvent OnDamaged;
    public UnityEvent OnDeath;

    public bool IsDead => isDead;
    public int CurrentHealth => currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        OnDamaged?.Invoke();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        OnDeath?.Invoke();

        if (CompareTag("Player") && GameManager.instance != null)
        {
            GameManager.instance.GameOver();
        }

        if (destroyOnDeath)
        {
            Destroy(gameObject);
        }
    }
}