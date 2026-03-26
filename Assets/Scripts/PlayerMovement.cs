using UnityEngine;
using System.Collections; // Required for Coroutine

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;

    private Rigidbody2D rb;
    private Vector2 movement;
    private bool isDashing = false;
    private float lastDashTime;
    private bool facingRight = true;
    public Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        animator.SetBool("isIdle", true);
    }

    void Update()
    {
        // Get input from WASD keys
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement.Normalize(); // Prevents faster diagonal movement

        // Prevent movement animations from interrupting the dash animation
        if (!isDashing)
        {
            if (movement.sqrMagnitude > 0)
            {
                animator.SetBool("isRunning", true);
                animator.SetBool("isIdle", false);
            }
            else
            {
                animator.SetBool("isRunning", false);
                animator.SetBool("isIdle", true);
            }
        }

        // Allow dash only if there is NO movement input
        if (Input.GetKeyDown(KeyCode.Space) && !isDashing && Time.time >= lastDashTime + dashCooldown && movement.sqrMagnitude == 0)
        {
            StartCoroutine(Dash());
        }

        // Flip player sprite if moving left/right
        if (movement.x > 0 && !facingRight)
        {
            Flip();
        }
        else if (movement.x < 0 && facingRight)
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
        if (!isDashing)
        {
            rb.linearVelocity = movement * moveSpeed;
        }
    }

    IEnumerator Dash()
    {
        isDashing = true;
        lastDashTime = Time.time;

        animator.SetTrigger("Dodge"); // Play dodge animation

        rb.linearVelocity = Vector2.right * dashSpeed * (facingRight ? 1 : -1); // Dash left or right based on facing direction

        yield return new WaitForSeconds(dashDuration); // Wait for dash duration

        isDashing = false;
        rb.linearVelocity = Vector2.zero; // Stop movement
    }
}
