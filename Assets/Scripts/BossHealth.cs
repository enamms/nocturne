using UnityEngine;
using UnityEngine.UI; // Required for UI elements

public class BossHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;
    public UnityEngine.UI.Slider healthBar;
    private BossStateManager bossState;
    public GameObject GameComplete;
    public GameObject guidePanel;
    public GameObject bossHealthBar;

    void Start()
    {
        currentHealth = maxHealth;
        healthBar.maxValue = maxHealth;
        healthBar.value = maxHealth;
        bossState = GetComponent<BossStateManager>();
    }

    public void TakeDamage(int damage)
    {
        if (bossState != null && !bossState.CanTakeDamage())
        {
            Debug.Log("Boss is in Angry State! Cannot take damage.");
            return;
        }

        currentHealth -= damage;
        healthBar.value = currentHealth;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Boss Defeated!");
        Time.timeScale = 0f;
        GameComplete.SetActive(true);
        bossHealthBar.SetActive(false);
        guidePanel.SetActive(false);
        Destroy(gameObject);
    }
}
