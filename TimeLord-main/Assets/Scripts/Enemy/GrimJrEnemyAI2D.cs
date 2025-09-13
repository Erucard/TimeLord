using UnityEngine;
using System.Collections;
using player;

[RequireComponent(typeof(Rigidbody2D))]
public class SwordEnemyAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform companion;
    public HealthBarBasics healthBar;
    public Animator animator;
    public XPProgession xpProgession;

    [Header("Movement & Sight")]
    public float speed = 2f;
    public float stoppingDistance = 0.5f;
    public float sightRange = 6f;
    public float chaseRange = 8f;
    public float attackRange = 1.5f;

    [Header("Combat")]
    public int maxHealth = 100;
    public int attackDamage = 10;
    public float timeBetweenAttacks = 2f;
    public float attackAnimDuration = 0.5f;
    public string[] attackTriggers = { "Attack1", "Attack2", "Attack3", "Attack4" };

    private int currentHealth;
    private bool alreadyAttacked = false;
    private bool swordDrawn = false;
    private bool isDead = false;

    private Rigidbody2D rb;
    private Transform currentTarget;
    private Vector3 lastKnownPosition;
    private bool hasLastKnownPosition = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = animator != null ? animator : GetComponent<Animator>();
        xpProgession = xpProgession != null ? xpProgession : GetComponent<XPProgession>();

        currentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.SetMaxHealth(maxHealth);
            healthBar.SetHealth(currentHealth);
        }

        FindTargets();
    }

    void FindTargets()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (companion == null)
            companion = GameObject.FindGameObjectWithTag("Companion")?.transform;
    }

    void Update()
    {
        if (isDead) return;

        ChooseTarget();

        bool targetInSight = currentTarget != null && Vector2.Distance(transform.position, currentTarget.position) <= sightRange;
        bool targetInChase = hasLastKnownPosition || (currentTarget != null && Vector2.Distance(transform.position, currentTarget.position) <= chaseRange);
        bool targetInAttack = currentTarget != null && Vector2.Distance(transform.position, currentTarget.position) <= attackRange;

        if (!targetInSight && !targetInChase && !targetInAttack)
        {
            IdleNoSword();
        }
        else if ((targetInSight || hasLastKnownPosition) && !targetInAttack)
        {
            ChaseTarget();
        }
        else if (targetInAttack && currentTarget == player)
        {
            AttackTarget();
        }

        UpdateAnimations();
    }

    void ChooseTarget()
    {
        if (player == null && companion == null) return;

        if (player != null && companion != null)
        {
            float distToPlayer = Vector2.Distance(transform.position, player.position);
            float distToCompanion = Vector2.Distance(transform.position, companion.position);

            currentTarget = (distToPlayer < distToCompanion * 0.8f || Random.value < 0.6f) ? player : companion;
        }
        else
        {
            currentTarget = player != null ? player : companion;
        }
    }

    void IdleNoSword()
    {
        rb.velocity = Vector2.zero;

        if (!swordDrawn)
            animator.Play("IdleWaitingNoSword");
        else
            animator.Play("IdleWithSword");
    }

    void ChaseTarget()
    {
        if (!swordDrawn)
        {
            animator.SetTrigger("DrawSword");
            swordDrawn = true;
        }

        Vector3 targetPos = currentTarget.position;

        if (Vector2.Distance(transform.position, currentTarget.position) <= sightRange)
        {
            lastKnownPosition = currentTarget.position;
            hasLastKnownPosition = true;
        }
        else if (hasLastKnownPosition && Vector2.Distance(transform.position, lastKnownPosition) < stoppingDistance)
        {
            hasLastKnownPosition = false;
            return;
        }

        Vector2 direction = (targetPos - transform.position).normalized;
        rb.velocity = direction * speed;
        FlipSprite(direction.x);
    }

    void AttackTarget()
    {
        rb.velocity = Vector2.zero;
        FlipSprite(currentTarget.position.x - transform.position.x);

        if (!alreadyAttacked && swordDrawn)
        {
            string randomAttack = attackTriggers[Random.Range(0, attackTriggers.Length)];
            animator.SetTrigger(randomAttack);

            alreadyAttacked = true;
            Invoke(nameof(DealDamage), attackAnimDuration);
            Invoke(nameof(ResetAttack), timeBetweenAttacks);

            AkSoundEngine.PostEvent("EnemyAttack", gameObject);
        }
    }

    void DealDamage()
    {
        if (currentTarget != null && currentTarget.CompareTag("Player"))
        {
            PlayerHealth playerHealth = currentTarget.GetComponent<PlayerHealth>();
            if (playerHealth != null)
                playerHealth.TakeDamage(attackDamage);
        }
    }

    void ResetAttack() => alreadyAttacked = false;

    void UpdateAnimations()
    {
        if (animator == null) return;
        animator.SetBool("IsRunning", rb.velocity.magnitude > 0.1f);
    }

    void FlipSprite(float dirX)
    {
        if (dirX != 0)
            transform.localScale = new Vector3(Mathf.Sign(dirX), 1, 1);
    }

    // =============================
    // == HEALTH & DEATH SECTION ==
    // =============================

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        if (healthBar != null)
            healthBar.SetHealth(currentHealth);

        Debug.Log($"{gameObject.name} took damage: {damage}. Remaining HP: {currentHealth}");
        AkSoundEngine.PostEvent("EnemyDamaged", gameObject);

        if (currentHealth <= 0)
            Die();
    }

    public bool IsAlive() => !isDead;

    void Die()
    {
        isDead = true;
        rb.velocity = Vector2.zero;
        animator.SetTrigger("Die");
        AkSoundEngine.PostEvent("EnemyDeath", gameObject);

        if (xpProgession != null)
            xpProgession.GainXP();

        StartCoroutine(WaitAndDestroy(1.5f));
    }

    private IEnumerator WaitAndDestroy(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (hasLastKnownPosition)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawSphere(lastKnownPosition, 0.2f);
        }
    }
}
