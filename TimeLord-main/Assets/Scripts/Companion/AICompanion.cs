using System.Collections;
using UnityEngine;

public class AICompanion : MonoBehaviour
{
    public Transform player;
    public float followDistance = 2f;
    public float speed = 3f;
    public float attackRange = 1.5f;
    public float attackCooldown = 1.5f;
    public int health = 100;
    public HealthBarBasics healthBar;

    public float healthDegradeRate = 1f;
    public int healthDegradeAmount = 1;

    public LayerMask enemyLayer;
    public LayerMask groundLayer;
    public Animator animator;

    public float sightWidth = 3f;
    public float sightLength = 5f;
    public Vector2 sightOffset = Vector2.zero;

    // Movement-related variables
    private Rigidbody2D rb;
    private Transform targetEnemy;
    private bool canAttack = true;
    private bool isFacingRight = true;
    private float lastOnGroundTime;
    private float coyoteTime = 0.1f;
    private float jumpForce = 7f; //reduce for less height
    private float checkGroundDistance = 0.5f;
    private float checkWallDistance = 0.4f;
    private bool isGrounded;
    private bool isOnWall;
    private float jumpCooldown = 0.2f;
    private float lastJumpTime;

    public float flyThresholdDistance = 5f;
    private bool isFlying = false;
    private Vector2 velocity = Vector2.zero; // for SmoothDamp flight
    
    private float wallStickTime = 0f;
    private float wallStickThreshold = 0.5f; // seconds before jumping off

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f; // Disable gravity
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        if (healthBar != null)
            healthBar.SetMaxHealth(health);

        StartCoroutine(DegradeHealthOverTime());
    }

    IEnumerator DegradeHealthOverTime()
    {
        while (health > 0)
        {
            yield return new WaitForSeconds(healthDegradeRate);
            health -= healthDegradeAmount;

            if (healthBar != null)
                healthBar.SetHealth(health);

            if (health <= 0)
            {
                Die();
                yield break;
            }
        }
    }
    public void Heal(int amount)
    {
        health += amount;
    
        // Get max health either from healthBar or use the initial health value (100)
        int maxHealth = healthBar != null ? healthBar.GetMaxHealth() : 100;
        health = Mathf.Min(health, maxHealth);
    
        if (healthBar != null)
            healthBar.SetHealth(health);
    }
    void Update()
    {
        // Update ground/wall detection
        //UpdateCollisionChecks();
        
        // Update target based on sight range
        ScanForEnemies();

        if (targetEnemy != null && IsEnemyAlive(targetEnemy))
        {
            AttackEnemy();
        }
        /*else
        {
            targetEnemy = null;
            FollowPlayer();
        }*/
    }
    private void FixedUpdate()
    {
        rb.gravityScale = isFlying ? 0f : 1f;
        rb.velocity = isFlying ? Vector2.zero : rb.velocity;
        
        if (targetEnemy == null || !IsEnemyAlive(targetEnemy))
        {
            targetEnemy = null;
            FollowPlayer();
        }
        if (!isFlying)
        {
            UpdateCollisionChecks();
        }
    }
    void UpdateCollisionChecks()
    {
        // Ground Check
        RaycastHit2D groundHit = Physics2D.BoxCast(
            transform.position,
            new Vector2(0.5f, 0.1f),
            0f,
            Vector2.down,
            checkGroundDistance,
            groundLayer
        );
        isGrounded = groundHit.collider != null;

        if (isGrounded)
        {
            lastOnGroundTime = coyoteTime;
        }
        else
        {
            lastOnGroundTime -= Time.deltaTime;
        }

        // Wall Check
        Vector2 wallCheckDir = isFacingRight ? Vector2.right : Vector2.left;
        RaycastHit2D wallHit = Physics2D.BoxCast(
            transform.position,
            new Vector2(0.1f, 0.5f),
            0f,
            wallCheckDir,
            checkWallDistance,
            groundLayer
        );
        isOnWall = wallHit.collider != null && !isGrounded;

        // Wall Stick Timer
        if (isOnWall && !isGrounded)
        {
            wallStickTime += Time.deltaTime;
        }
        else
        {
            wallStickTime = 0f;
        }
    }
    bool IsBlockedAhead()
    {
        Vector2 dir = isFacingRight ? Vector2.right : Vector2.left;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, 0.3f, groundLayer);
        return hit.collider != null;
    }
    
    void ScanForEnemies()
    {
        Vector2 origin = (Vector2)transform.position + sightOffset;
        Vector2 size = new Vector2(sightLength, sightWidth);
        Vector2 direction = isFacingRight ? Vector2.right : Vector2.left;

        Collider2D[] hits = Physics2D.OverlapBoxAll(origin, size, 0f, enemyLayer);

        float minDist = Mathf.Infinity;
        Transform closest = null;

        foreach (var hit in hits)
        {
            EnemyHealth enemyHealth = hit.GetComponent<EnemyHealth>();
            if (enemyHealth != null && enemyHealth.IsAlive())
            {
                float dist = Vector2.Distance(transform.position, hit.transform.position);
                if (dist < minDist)
                {
                    minDist = dist;
                    closest = hit.transform;
                }
            }
        }
        targetEnemy = closest;
    }

    void AttackEnemy()
    {
        float distance = Vector2.Distance(transform.position, targetEnemy.position);

        if (distance > attackRange)
        {
            // Move towards the enemy
            Vector2 direction = (targetEnemy.position - transform.position).normalized;
            transform.position += (Vector3)(direction * speed * Time.deltaTime);
            animator.SetBool("isRunning", true);
            Flip(direction.x);
        }
        else
        {
            animator.SetBool("isRunning", false);

            if (canAttack)
                StartCoroutine(PerformAttack());
        }
    }

    IEnumerator PerformAttack()
    {
        canAttack = false;
        animator.SetTrigger("Melee");

        yield return new WaitForSeconds(0.3f); // Wait before dealing damage

        if (targetEnemy != null)
        {
            EnemyHealth enemyScript = targetEnemy.GetComponent<EnemyHealth>();
            if (enemyScript != null && enemyScript.IsAlive())
                enemyScript.TakeDamage(10); // Auto-destroy on hit
        }

        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }

    void FollowPlayer()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        // Fly if too far
        if (distance > flyThresholdDistance)
        {
            isFlying = true;
            FlyTowardsPlayer();
        }
        else
        {
            isFlying = false;
            WalkAndJumpTowardsPlayer();
        }
    }
    void FlyTowardsPlayer()
    {
        Vector2 hoverOffset = new Vector2(-1f, 1f + Mathf.Sin(Time.time * 2f) * 0.2f);
        Vector2 targetPosition = (Vector2)player.position + hoverOffset;        Vector2 smoothPosition = Vector2.SmoothDamp(transform.position, targetPosition, ref velocity, 0.3f);
        transform.position = smoothPosition;

        animator.SetBool("isRunning", true);
        Flip(targetPosition.x - transform.position.x);
    }

    void WalkAndJumpTowardsPlayer()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance > followDistance)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            MoveTowards(direction);
            animator.SetBool("isRunning", true);
            Flip(direction.x);

            if (lastOnGroundTime > 0 &&
                player.position.y > transform.position.y + 0.8f &&
                !isOnWall &&
                Time.time > lastJumpTime + jumpCooldown)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                lastOnGroundTime = 0;
                lastJumpTime = Time.time;
            }
        }
        else
        {
            animator.SetBool("isRunning", false);
        }
    }

    void MoveTowards(Vector2 direction)
    {
        float targetSpeed = direction.x * speed;
        float speedDif = targetSpeed - rb.velocity.x;
        float movement = speedDif * 10f;
        rb.AddForce(movement * Vector2.right);

        // Wall jump if stuck on a wall and blocked
        if (isOnWall && wallStickTime > wallStickThreshold && IsBlockedAhead() && Time.time > lastJumpTime + jumpCooldown)
        {
            float randomKick = Random.Range(0.3f, 0.5f); // natural variation
            rb.velocity = new Vector2(-direction.x * jumpForce * randomKick, jumpForce * 0.8f);
            lastJumpTime = Time.time;
            wallStickTime = 0f;
        }
    }

    void Flip(float moveDirection)
    {
        if ((moveDirection > 0 && !isFacingRight) || (moveDirection < 0 && isFacingRight))
        {
            isFacingRight = !isFacingRight;
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }

    void Die()
    {
        animator.SetTrigger("Die");
        this.enabled = false;
        StartCoroutine(WaitAndDestroy(1f));

        AkSoundEngine.PostEvent("CompanionDeath", gameObject);//WWISE
    }

    IEnumerator WaitAndDestroy(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector2 origin = (Vector2)transform.position + sightOffset;
        Vector2 size = new Vector2(sightLength, sightWidth);
        Gizmos.DrawWireCube(origin, size);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        
        Gizmos.color = Color.green; //groundcheck
        Gizmos.DrawWireCube(transform.position + Vector3.down * checkGroundDistance, new Vector3(0.5f, 0.1f, 0));
        Gizmos.color = Color.blue; //wallcheck
        Vector2 wallCheckDir = isFacingRight ? Vector2.right : Vector2.left;
        Gizmos.DrawWireCube(transform.position + (Vector3)wallCheckDir * checkWallDistance, new Vector3(0.1f, 0.5f, 0));
    }

    bool IsEnemyAlive(Transform enemy)
    {
        if (enemy == null) return false;
        EnemyHealth health = enemy.GetComponent<EnemyHealth>();
        return health != null && health.IsAlive();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (healthBar != null)
            healthBar.SetHealth(health);

        if (health <= 0)
            Die();

        AkSoundEngine.PostEvent("CompanionDamaged", gameObject); //WWISE
    }
}
