using UnityEngine;
using System.Collections;

public class BossStateManager : MonoBehaviour
{
    public GameObject bossHealthBar;
    public GameObject enemyPrefab; // Assign an enemy prefab in the Inspector
    public Transform[] spawnPoints; // Assign multiple spawn points for enemies

    private bool isVulnerable = false;
    private Animator bossAnimator;
    public GameObject spawnPointHandler;

    void Start()
    {
        bossAnimator = GetComponent<Animator>();
        StartCoroutine(StateCycle());
    }

    IEnumerator StateCycle()
    {
        while (true)
        {
            // Angry State (Summon enemies, cannot be damaged)
            SetAngryState();
            yield return new WaitForSeconds(10f); // Wait for 30 seconds

            // Vulnerable State (Can be damaged)
            SetVulnerableState();
            yield return new WaitForSeconds(10f); // Wait for another 30 seconds
        }
    }

    void SetAngryState()
    {
        StartCoroutine(SummonEnemies());
        isVulnerable = false;
        //bossHealthBar.SetActive(false); // Hide health bar
        bossAnimator.SetBool("isAngry", true);
        bossAnimator.SetBool("isVulnerable", false);
        spawnPointHandler.SetActive(true);

        
        // Summon enemies at spawn points
        
    }

    IEnumerator SummonEnemies()
    {
        foreach (Transform spawnPoint in spawnPoints)
        {
            Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
        }
        yield return new WaitForSeconds(3f);
        Debug.Log("Boss is ANGRY! Summoning enemies.");
    }

    void SetVulnerableState()
    {
        isVulnerable = true;
        //bossHealthBar.SetActive(true); // Show health bar
        bossAnimator.SetBool("isAngry", false);
        bossAnimator.SetBool("isVulnerable", true);

        Debug.Log("Boss is VULNERABLE! Player can attack now.");
    }

    public bool CanTakeDamage()
    {
        return isVulnerable;
    }
}
