using UnityEngine;
using System.Collections;  // Add this line to fix the IEnumerator issue

public class EnemyHealth : MonoBehaviour
{
    public int health = 100;
    public HealthBarBasics healthBar;  // Reference to the HealthBar UI
    public Animator animator; //  Reference to the Animator
    private XPProgession xpProgession;

    public int xpValue = 50;
    void Start()
    {
        if (healthBar != null)
        {
            healthBar.SetMaxHealth(health);
            healthBar.SetHealth(health); // Set current health to max
        }

        xpProgession = GetComponent<XPProgession>();
    }

    // Call this method to deal damage to the enemy
    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log("Enemy took damage! Health: " + health);

        // Update the health bar
        if (healthBar != null)
        {
            healthBar.SetHealth(health);
        }

        if (health <= 0)
        {
            Die();
            //KillManager.Instance.EnemyKilled(); if there is a killmanager
        }

        AkSoundEngine.PostEvent("EnemyDamaged", gameObject);//WWISE
    }
    public bool IsAlive()
    {
        return health > 0;
    }
    void Die()
    {
        Debug.Log("Enemy has died!");
        xpProgession.GainXP();
        animator.SetTrigger("Die");

        StartCoroutine(WaitAndDestroy(1.5f));  // seconds delay

        AkSoundEngine.PostEvent("EnemyDeath", gameObject);//WWISE
    }

    private IEnumerator WaitAndDestroy(float delay)
    {
        yield return new WaitForSeconds(delay);  // Wait for the specified delay
        Destroy(gameObject);  // Destroy the game object after the delay
    }
}