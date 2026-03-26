using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public float damageMultiplier = 1f;
    public Transform attackPoint;
    public float attackRange = 1f;
    public int attackDamage = 10;
    public LayerMask enemyLayers;
    public Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Left Click
        {
            Attack();
        }
    }

    void Attack()
{
    animator.SetTrigger("Attack");
    Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

    foreach (Collider2D enemy in hitEnemies)
    {
        Vector2 knockbackDirection = (enemy.transform.position - transform.position).normalized;
        enemy.GetComponent<EnemyHealth>()?.TakeDamage(attackDamage, knockbackDirection);
    }
    
}



    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
