using UnityEngine;

// Shared health script for both the player and the enemies.
public class CombatHealth : MonoBehaviour
{
    public int maxHealth = 100;

    private int currentHealth;

    private void Awake()
    {
        if (maxHealth <= 0)
        {
            Debug.LogWarning(gameObject.name + ": Max Health must be above 0. Using 1 instead.");
            maxHealth = 1;
        }

        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            Debug.LogWarning(gameObject.name + ": Damage must be above 0 (got " + damage + ").");
            return;
        }

        if (IsDead())
            return;

        // Health never drops below 0.
        currentHealth = Mathf.Max(0, currentHealth - damage);
        Debug.Log(gameObject.name + " Health: " + currentHealth);
    }

    public bool IsDead()
    {
        return currentHealth <= 0;
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }
}
