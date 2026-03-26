using UnityEngine;
using TMPro;
using System.Collections; // Add this to fix the error

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 10f;
    public int maxBullets = 10;  // Max bullets before reloading
    public float reloadTime = 2f; // Reload cooldown time
    private int currentBullets;
    private bool isReloading = false;
    public Animator animator;

    public TextMeshProUGUI bulletText;  // Assign in Inspector
    public TextMeshProUGUI reloadText;  // Assign in Inspector

    void Start()
    {
        currentBullets = maxBullets;
        animator = GetComponent<Animator>();
        UpdateBulletUI();
        reloadText.gameObject.SetActive(false); // Hide reload text initially
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(1) && !isReloading) // Right-click to shoot
        {
            animator.SetTrigger("Shoot");
            if (currentBullets > 0)
            {
                Shoot();
                currentBullets--;
                UpdateBulletUI();

                if (currentBullets == 0)
                {
                    StartCoroutine(Reload());
                }
            }
        }
    }

    void Shoot()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;
        Vector2 shootDirection = (mousePos - transform.position).normalized;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.linearVelocity = shootDirection * bulletSpeed;

        bullet.transform.rotation = Quaternion.LookRotation(Vector3.forward, shootDirection);
    }

    IEnumerator Reload()
    {
        isReloading = true;
        reloadText.gameObject.SetActive(true); // Show reloading text
        yield return new WaitForSeconds(reloadTime);
        currentBullets = maxBullets;
        isReloading = false;
        reloadText.gameObject.SetActive(false); // Hide reloading text
        UpdateBulletUI();
    }

    void UpdateBulletUI()
    {
        bulletText.text = "Bullets: " + currentBullets;
    }
}
