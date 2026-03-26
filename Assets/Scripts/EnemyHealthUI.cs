using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthUI : MonoBehaviour
{
    public Image[] hearts; // Assign 3 heart images in Inspector
    public EnemyHealth enemyHealth;

    public void UpdateHearts()
    {
        int health = enemyHealth.currentHealth;

        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(health > i * 10);
        }
    }
}
