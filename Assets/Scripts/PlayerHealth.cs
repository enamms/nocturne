using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public PlayerHealthUI healthUI;
    public float healthDrainRate = 1f; // Health lost per second
    public int healthPerKill = 10; // Health gained when killing an enemy

    private Rigidbody2D rb;
    public float knockbackForce = 7f;
    public float knockbackDuration = 0.2f;
    private bool isKnockedBack = false;
    public GameObject GameOver;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        healthUI.UpdateHealthBar();
        InvokeRepeating(nameof(DrainHealth), 1f, 1f); // Lose health every second
    }

    private void DrainHealth()
    {
        if (currentHealth > 0)
        {
            TakeDamage((int)healthDrainRate, Vector2.zero); // No knockback from passive health drain
        }
    }

    public void TakeDamage(int damage, Vector2 knockbackDirection)
    {
        if (isKnockedBack) return; // Prevent multiple knockbacks at once

        currentHealth = Mathf.Max(currentHealth - damage, 0); // Ensure health doesn’t go below 0
        healthUI.UpdateHealthBar();
        Debug.Log("Player took " + damage + " damage!");

        if (knockbackDirection != Vector2.zero)
        {
            ApplyKnockback(knockbackDirection);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void ApplyKnockback(Vector2 direction)
    {
        isKnockedBack = true;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);
        Invoke(nameof(ResetKnockback), knockbackDuration);
    }

    void ResetKnockback()
    {
        isKnockedBack = false;
        rb.linearVelocity = Vector2.zero;
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth); // Prevent overhealing
        healthUI.UpdateHealthBar();
        Debug.Log("Player healed " + amount + " HP!");
    }

    void Die()
    {
        Debug.Log("Player Died!");
        Time.timeScale = 0f;
        GameOver.SetActive(true);
        // Add respawn or game-over logic here
    }
}
