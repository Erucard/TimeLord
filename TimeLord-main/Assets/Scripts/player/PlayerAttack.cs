using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Parameters")]
    [SerializeField] private float attackRange = 0.8f;
    [SerializeField] public  int attackDamage = 20;
    [SerializeField] private float attackCooldown = 0.5f;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Dagger Throw")]
    [SerializeField] private GameObject daggerPrefab;
    [SerializeField] public float daggerCooldown = 1f;
    [SerializeField] private int daggerDamage = 15;
    
    [Header("References")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private Animator animator;
    
    private float lastAttackTime = 0f;
    private float lastDaggerTime = 0f;
    private PlayerMovement playerMovement;
    private BoosHealth boosHealth;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= lastAttackTime + attackCooldown)
        {
            Attack();
            lastAttackTime = Time.time;
        }
        // Dagger throw (right mouse button)
        if (Input.GetMouseButtonDown(1) && Time.time >= lastDaggerTime + daggerCooldown)
        {
            ThrowDagger();
            lastDaggerTime = Time.time;
        }
    }

    private void Attack()
    {
        // Play attack animation
        animator.SetTrigger("Attack");

        // Detect enemies in range
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        // Damage enemies
        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
            if (enemyHealth != null && enemyHealth.IsAlive())
            {
                enemyHealth.TakeDamage(attackDamage);

                // Optional: Apply knockback
                ApplyKnockback(enemy.GetComponent<Rigidbody2D>());
            }
        }
        
        if (boosHealth != null && boosHealth.IsAlive())
        {
            boosHealth.TakeDamage(attackDamage);

            // Optional: Apply knockback
            ApplyKnockback(GetComponent<Rigidbody2D>());
        }

        AkSoundEngine.PostEvent("CompanionAttack", gameObject); // WWISE
    }
    private void ThrowDagger()
    {
        //animator.SetTrigger("Throw");

        // Instantiate the dagger
        GameObject dagger = Instantiate(daggerPrefab, attackPoint.position, Quaternion.identity);
        DaggerProjectile daggerScript = dagger.GetComponent<DaggerProjectile>();

        // Initialize with player's facing direction
        daggerScript.Initialize(playerMovement.IsFacingRight);

        //add attack damage here- the value of the damage is the dagger attack value 
        
        AkSoundEngine.PostEvent("PlayerAttackRanged", gameObject); // WWISE
    }
    private void ApplyKnockback(Rigidbody2D enemyRb)
    {
        if (enemyRb != null)
        {
            // Calculate knockback direction based on player facing direction
            Vector2 knockbackDirection = playerMovement.IsFacingRight ? Vector2.right : Vector2.left;
            knockbackDirection += Vector2.up * 0.3f; // Add slight upward force
            
            // Apply knockback force
            enemyRb.AddForce(knockbackDirection.normalized * 5f, ForceMode2D.Impulse);
        }
    }

    // Visualize attack range in editor
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}