using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Animator animator;
    public float moveSpeed = 3f;
    public float detectionRange = 5f;
    public float attackRange = 1.2f;
    public float attackCooldown = 1f;
    public float attackPauseDuration = 0.5f; // Time the enemy stops moving after attacking

    private Transform player;
    private Rigidbody2D rb;
    private bool facingRight = true;
    private bool isChasing = false;
    private bool canAttack = true;
    private bool isPaused = false; // Flag to prevent movement after attack

    void Start()
    {
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (!isPaused) // Only update chasing if not paused
        {
            if (distanceToPlayer <= detectionRange)
            {
                isChasing = true;
            }
            else
            {
                isChasing = false;
                rb.linearVelocity = Vector2.zero;
            }
        }

        if (isChasing && distanceToPlayer <= attackRange && canAttack)
        {
            AttackPlayer();
        }

        // Check if the enemy needs to flip
    if (rb.linearVelocity.x > 0 && !facingRight)
    {
        Flip();
    }
    else if (rb.linearVelocity.x < 0 && facingRight)
    {
        Flip();
    }
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    void FixedUpdate()
    {
        if (isChasing && !isPaused && Vector2.Distance(transform.position, player.position) > attackRange)
        {
            ChasePlayer();
        }
        else {
            animator.SetBool("isRunning", false);
        }
    }

    void ChasePlayer()
    {
        animator.SetBool("isRunning", true);
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }

    void AttackPlayer()
{
    canAttack = false;
    isPaused = true; // Stop enemy movement
    rb.linearVelocity = Vector2.zero; // Stop movement immediately
    Debug.Log("Enemy Attacks!");

    // Calculate knockback direction (from enemy to player)
    Vector2 knockbackDirection = (player.position - transform.position).normalized;

    // Apply knockback to player
    PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
    if (playerHealth != null)
    {
        playerHealth.TakeDamage(10, knockbackDirection);
    }

    // Wait before allowing movement & next attack
    Invoke(nameof(ResetAttack), attackCooldown);
    Invoke(nameof(ResumeMovement), attackPauseDuration);
}


    void ResetAttack()
    {
        canAttack = true;
    }

    void ResumeMovement()
    {
        isPaused = false;
    }
}
