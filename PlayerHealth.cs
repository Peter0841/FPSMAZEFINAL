using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        HudManager.Instance?.UpdateHealth(currentHealth, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;
        if (currentHealth <= 0) Die();
        currentHealth -= amount;
        HudManager.Instance?.UpdateHealth(currentHealth, maxHealth);

    }

    void Die()
    {
        GameManager.Instance.PlayerDied();
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        HudManager.Instance?.UpdateHealth(currentHealth, maxHealth);
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
    }
}