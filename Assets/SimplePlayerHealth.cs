using UnityEngine;

/// <summary>
/// Simple Player Health - Phase 4
/// Manages player health and provides access for UI
/// </summary>
public class SimplePlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth = 100;

    void Start()
    {
        currentHealth = maxHealth;
        Debug.Log($"Player Health initialized - {currentHealth}/{maxHealth} HP");
    }

    // Method to take damage
    public void TakeDamage(int damage)
    {
        currentHealth = Mathf.Max(0, currentHealth - damage);
        Debug.Log($"Player took {damage} damage - Health: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Debug.Log("Player died!");
            // We can add death handling later if needed
        }
    }

    // Method to heal
    public void Heal(int healAmount)
    {
        currentHealth = Mathf.Min(maxHealth, currentHealth + healAmount);
        Debug.Log($"Player healed {healAmount} HP - Health: {currentHealth}/{maxHealth}");
    }

    // Public getters for UI
    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }

    public float GetHealthPercentage()
    {
        return (float)currentHealth / maxHealth;
    }

    // For testing - damage on key press
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(10);
        }
        else if (Input.GetKeyDown(KeyCode.G))
        {
            Heal(10);
        }
    }
}