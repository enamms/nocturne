using UnityEngine;

public class FreezeBoss : MonoBehaviour
{
    public GameObject boss;
    public GameObject bossHealthBar;
    
    private Rigidbody2D bossRb;
    public Animator bossAnimator;

    void Start()
    {
        bossRb = boss.GetComponent<Rigidbody2D>();
        bossAnimator = boss.GetComponent<Animator>();

        // Freeze boss at the start
        bossRb.linearVelocity = Vector2.zero; // Stop movement
        bossRb.isKinematic = true; // Prevent physics movement
        bossAnimator.enabled = false; // Pause animation

        bossHealthBar.SetActive(false); // Hide health bar
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // Ensure only player can trigger
        {
            bossRb.isKinematic = false; // Re-enable movement
            bossAnimator.enabled = true; // Resume animations
            bossHealthBar.SetActive(true); // Show health bar

            Destroy(gameObject); // Remove trigger after activation
        }
    }
}

