using UnityEngine;

public class BossTrigger : MonoBehaviour
{
    public GameObject boss;
    public GameObject bossHealthBar;

    private Rigidbody2D bossRb;
    public Animator bossAnimator;

    void Start()
    {
        bossRb = boss.GetComponent<Rigidbody2D>();
        bossAnimator = boss.GetComponent<Animator>();

        // Initially freeze the boss
        bossRb.linearVelocity = Vector2.zero;
        bossRb.isKinematic = true;
        bossAnimator.enabled = false;

        bossHealthBar.SetActive(false); // Hide health bar at start
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // Ensure only the player can trigger
        {
            // Unfreeze boss
            bossRb.isKinematic = false;
            bossAnimator.enabled = true;

            // Show health bar
            bossHealthBar.SetActive(true);

            // Remove this trigger after activation
            Destroy(gameObject);
        }
    }
}
