using UnityEngine;

public class DaggerProjectile : MonoBehaviour
{
    [Header("Dagger Parameters")]
    [SerializeField] private float speed = 15f;
    [SerializeField] private float gravity = 0.5f;
    [SerializeField] private int damage = 13;
    [SerializeField] private float stickTime = 2f; // Time dagger stays stuck before disappearing
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private LayerMask stickLayer; // Layers where dagger should stick (floor, walls)
    
    [Header("Components")]
    [SerializeField] private Collider2D daggerCollider;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private bool isFacingRight;
    private bool isStuck = false;
    private float destroyTimer;

    private void Awake()
    {
        destroyTimer = stickTime;
    }

    public void Initialize(bool facingRight)
    {
        isFacingRight = facingRight;
        if (!isFacingRight)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    private void Update()
    {
        if (!isStuck)
        {
            // Apply gravity while in air
            rb.velocity += Vector2.down * gravity * Time.deltaTime;
        }
        else
        {
            // Countdown when stuck
            destroyTimer -= Time.deltaTime;
            if (destroyTimer <= 0)
            {
                Destroy(gameObject);
            }
        }
    }

    private void FixedUpdate()
    {
        if (!isStuck)
        {
            // Move the dagger horizontally
            float direction = isFacingRight ? 1 : -1;
            rb.velocity = new Vector2(direction * speed, rb.velocity.y);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if we hit an enemy
        if (((1 << collision.gameObject.layer) & enemyLayer) != 0)
        {
            EnemyHealth enemyHealth = collision.GetComponent<EnemyHealth>();
            if (enemyHealth != null && enemyHealth.IsAlive())
            {
                enemyHealth.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
        // Check if we hit something to stick to
        else if (((1 << collision.gameObject.layer) & stickLayer) != 0)
        {
            StickDagger();
        }
    }

    private void StickDagger()
    {
        isStuck = true;
        
        // Stop all physics
        rb.velocity = Vector2.zero;
        rb.isKinematic = true;
        rb.gravityScale = 0;
        
        // Disable collision
        if (daggerCollider != null)
        {
            daggerCollider.enabled = false;
        }
        
        // Optional: Play stick sound/particle effect
    }

    // For debugging - shows the dagger's facing direction
    private void OnDrawGizmos()
    {
        if (!isStuck)
        {
            Gizmos.color = Color.red;
            Vector3 direction = isFacingRight ? Vector3.right : Vector3.left;
            Gizmos.DrawLine(transform.position, transform.position + direction * 0.5f);
        }
    }
}