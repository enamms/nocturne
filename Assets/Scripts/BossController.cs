using UnityEngine;
using System.Collections;

public class BossController : MonoBehaviour
{
    public enum BossState { Attacking, Vulnerable }
    public BossState currentState;

    public float attackDuration = 5f;
    public float vulnerableDuration = 3f;

    public GameObject lightBeamPrefab; // Assign in Inspector
    public GameObject meteorPrefab;    // Assign in Inspector
    public Transform[] meteorSpawnPoints; // Positions for meteors

    private bool isVulnerable = false;

    void Start()
    {
        StartCoroutine(StateMachine());
    }

    IEnumerator StateMachine()
    {
        while (true)
        {
            // ATTACKING STATE
            currentState = BossState.Attacking;
            isVulnerable = false;
            StartAttacks();
            yield return new WaitForSeconds(attackDuration);

            // VULNERABLE STATE
            currentState = BossState.Vulnerable;
            isVulnerable = true;
            StopAttacks();
            yield return new WaitForSeconds(vulnerableDuration);
        }
    }

    void StartAttacks()
    {
        // Example attack calls
        InvokeRepeating("ShootLightBeam", 0f, 1.5f); // Light beam every 1.5s
        InvokeRepeating("SpawnMeteor", 0f, 2.5f); // Meteors every 2.5s
    }

    void StopAttacks()
    {
        CancelInvoke("ShootLightBeam");
        CancelInvoke("SpawnMeteor");
    }

    void ShootLightBeam()
    {
        // Instantiate a light beam attack
        Instantiate(lightBeamPrefab, transform.position, Quaternion.identity);
    }

    void SpawnMeteor()
    {
        // Spawn a meteor at a random spawn point
        Transform spawnPoint = meteorSpawnPoints[Random.Range(0, meteorSpawnPoints.Length)];
        Instantiate(meteorPrefab, spawnPoint.position, Quaternion.identity);
    }

    public void TakeDamage(int damage)
    {
        if (isVulnerable)
        {
            // Reduce boss health
            Debug.Log("Boss takes damage!");
        }
        else
        {
            Debug.Log("Boss is immune!");
        }
    }
}
