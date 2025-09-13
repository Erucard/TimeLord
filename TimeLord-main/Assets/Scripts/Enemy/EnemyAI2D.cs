using UnityEngine;
using System.Collections;
using player;

public class EnemyAI2D : MonoBehaviour
{
    public Transform player;
    public Transform companion;
    
    public float speed = 2f;
    private Rigidbody2D rb;
    public float stoppingDistance = 0.5f;
    
    public HealthBarBasics healthBar;
    public EnemyHealth enemyHealth;
    
    [SerializeField]public Animator _animator;
    private string[] attackTriggers = { "Attack1", "Attack2", "Attack3", "Attack4" };

    // Patrol
    public Transform[] patrolPoints; // Assign patrol points in inspector
    private int currentPatrolIndex = 0;
    public float waypointPauseTime = 0.5f;
    private bool isWaitingAtPoint = false;

    // Attack and sight
    public float sightRange = 6f;
    public float chaseRange = 8f; // Range to continue chasing after losing sight
    public float attackRange = 1.5f;
    public float timeBetweenAttacks = 2f;
    public int attackDamage = 10;
    public float attackAnimDuration = 0.5f;
    private bool alreadyAttacked = false;
    
    private Transform currentTarget;
    private Vector3 lastKnownPosition;
    private bool hasLastKnownPosition = false;
    
    void Awake()
    {
        _animator = GetComponent<Animator>();
        if (_animator == null)
        {
            _animator = GetComponentInChildren<Animator>();
        }
    
        rb = GetComponent<Rigidbody2D>();
        enemyHealth = GetComponent<EnemyHealth>();

        FindTargets();
        
        // Initialize health bar
        if (healthBar != null && enemyHealth != null)
        {
            healthBar.SetMaxHealth(enemyHealth.health);
            healthBar.SetHealth(enemyHealth.health);
        }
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
        if (_animator != null && !_animator.enabled)
        {
            _animator.enabled = true;
        }
        if (enemyHealth != null && !enemyHealth.IsAlive())
            return;

        ChooseTarget();
        
        bool targetInSightRange = currentTarget != null && 
                                Vector2.Distance(transform.position, currentTarget.position) <= sightRange;
        bool targetInChaseRange = hasLastKnownPosition || 
                                (currentTarget != null && 
                                Vector2.Distance(transform.position, currentTarget.position) <= chaseRange);
        bool targetInAttackRange = currentTarget != null && 
                                 Vector2.Distance(transform.position, currentTarget.position) <= attackRange;

        if (!targetInSightRange && !targetInChaseRange && !targetInAttackRange)
        {
            Patrol();
        }
        else if ((targetInSightRange || hasLastKnownPosition) && !targetInAttackRange)
        {
            ChaseTarget();
        }
        else if (targetInAttackRange && (targetInSightRange || targetInChaseRange))
        {
            AttackTarget();
        }

        UpdateAnimations();
    }

    void ChooseTarget()
    {
        if (player == null && companion == null) return;

        // Target priority system
        if (player != null && companion != null)
        {
            float distToPlayer = Vector2.Distance(transform.position, player.position);
            float distToCompanion = Vector2.Distance(transform.position, companion.position);

            // Prefer closer target with some randomness
            if (distToPlayer < distToCompanion * 0.8f || Random.value < 0.6f)
                currentTarget = player;
            else
                currentTarget = companion;
        }
        else
        {
            currentTarget = player != null ? player : companion;
        }
    }

    void Patrol()
    {
        if (patrolPoints.Length == 0 || isWaitingAtPoint) return;

        Transform targetPoint = patrolPoints[currentPatrolIndex];
        Vector2 direction = (targetPoint.position - transform.position).normalized;
        rb.velocity = direction * speed;
        FlipSprite(direction.x);

        if (Vector2.Distance(transform.position, targetPoint.position) < stoppingDistance)
        {
            StartCoroutine(WaitAtWaypoint());
        }
    }

    IEnumerator WaitAtWaypoint()
    {
        isWaitingAtPoint = true;
        rb.velocity = Vector2.zero;
        yield return new WaitForSeconds(waypointPauseTime);
        
        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
        isWaitingAtPoint = false;
    }

    void ChaseTarget()
    {
        Vector3 targetPosition = currentTarget.position;

        // Update last known position if target is in sight
        if (Vector2.Distance(transform.position, currentTarget.position) <= sightRange)
        {
            lastKnownPosition = currentTarget.position;
            hasLastKnownPosition = true;
            targetPosition = currentTarget.position;
        }
        else if (hasLastKnownPosition)
        {
            targetPosition = lastKnownPosition;
            
            // Check if reached last known position
            if (Vector2.Distance(transform.position, lastKnownPosition) < stoppingDistance)
            {
                hasLastKnownPosition = false;
                return;
            }
        }

        Vector2 direction = (targetPosition - transform.position).normalized;
        rb.velocity = direction * speed;
        FlipSprite(direction.x);
    }

    void AttackTarget()
    {
        rb.velocity = Vector2.zero;
        FlipSprite(currentTarget.position.x - transform.position.x);

        if (!alreadyAttacked && _animator != null)
        {
            // Select random attack ("Attack1" or "Attack2")
            string randomAttack = attackTriggers[Random.Range(0, attackTriggers.Length)];

            // Check if the trigger exists in the Animator
            if (HasTriggerParameter(randomAttack))
            {
                _animator.SetTrigger(randomAttack);  // This will set either "Attack1" or "Attack2"
                Invoke(nameof(DealDamage), attackAnimDuration * 1.5f);
                alreadyAttacked = true;
                Invoke(nameof(ResetAttack), timeBetweenAttacks);
            }
            else
            {
                Debug.LogWarning($"Attack trigger '{randomAttack}' not found in Animator", gameObject);
            }
        }
        
        //AkSoundEngine.PostEvent("EnemyAttack", gameObject);//WWISE
    }
    private bool HasTriggerParameter(string paramName)
    {
        if (_animator == null) return false;
    
        foreach (AnimatorControllerParameter param in _animator.parameters)
        {
            if (param.name == paramName && param.type == AnimatorControllerParameterType.Trigger)
                return true;
        }
        return false;
    }

    void DealDamage()
    {
        if (currentTarget == null) return;

        if (currentTarget.CompareTag("Player"))
        {
            PlayerHealth playerHealth = currentTarget.GetComponent<PlayerHealth>();
            if (playerHealth != null) playerHealth.TakeDamage(attackDamage);
        }
        else if (currentTarget.CompareTag("Companion"))
        {
            AICompanion companion = currentTarget.GetComponent<AICompanion>();
            if (companion != null) companion.TakeDamage(attackDamage);
        }
    }

    void ResetAttack() => alreadyAttacked = false;

    void FlipSprite(float directionX)
    {
        if (directionX != 0)
            transform.localScale = new Vector3(Mathf.Sign(directionX), 1, 1);
    }

    void UpdateAnimations()
    {
        if (_animator == null) return;
        _animator.SetBool("IsRunning", rb.velocity.magnitude > 0.1f);
    }

    void OnDrawGizmosSelected()
    {
        // Draw sight range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
        
        // Draw chase range
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
        
        // Draw attack range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        
        // Draw last known position
        if (hasLastKnownPosition)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawSphere(lastKnownPosition, 0.3f);
        }
    }
}
