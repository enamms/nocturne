using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 30;
    public int currentHealth;
    public EnemyHealthUI healthUI;

    public Transform enemyTransform;
     public Vector3 offset = new Vector3(0, 1f, 0);
    private Rigidbody2D rb;
    public float knockbackForce = 5f;
    public float knockbackDuration = 0.2f;
    public bool isKnockedBack = false;
    public int healthRestoreOnDeath = 10; // Amount of health player gains when this enemy dies
    public Animator animator;

    private EnemyAI enemyAI; // Reference to EnemyAI script

    void Start()
    {
        animator = GetComponent<Animator>();
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        enemyAI = GetComponent<EnemyAI>(); // Get the EnemyAI script
        healthUI.UpdateHearts();
    }

    void Update()
    {
        if (enemyTransform != null)
        {
            transform.position = enemyTransform.position + offset;
        }
    }

    public void TakeDamage(int damage, Vector2 knockbackDirection)
    {
        currentHealth -= damage;
        healthUI.UpdateHearts();
        Debug.Log(gameObject.name + " took " + damage + " damage!");

        ApplyKnockback(knockbackDirection);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void ApplyKnockback(Vector2 direction)
    {
        if (rb != null)
        {
            isKnockedBack = true;
            if (enemyAI != null) enemyAI.enabled = false; // Disable AI during knockback

            rb.linearVelocity = Vector2.zero; // Reset velocity
            rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);
            Invoke(nameof(ResetKnockback), knockbackDuration);
        }
    }

    void ResetKnockback()
    {
        isKnockedBack = false;
        if (enemyAI != null) enemyAI.enabled = true; // Re-enable AI after knockback
        rb.linearVelocity = Vector2.zero; // Stop knockback movement
    }

    private void Die()
{
    PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>(); // Get reference to player health
    if (playerHealth != null)
    {
        playerHealth.Heal(healthRestoreOnDeath); // Heal the player
    }

    Destroy(gameObject);
}

}
