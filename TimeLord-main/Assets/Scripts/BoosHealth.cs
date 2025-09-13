using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BoosHealth : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth = 300;
    public PlayerAttack damage;
    public HealthBarBasics healthBar;
    public DoorInteraction doorInteraction;
    void Start()
    {
        currentHealth = maxHealth; 
    }

    public void TakeDamage(int attackDamage)
    {
        currentHealth -= damage.attackDamage;
        Debug.Log("Enemy took damage! Health: " + currentHealth);

        // Update the health bar
        if (healthBar != null)
        {
            healthBar.SetHealth(currentHealth);
        }

        if (currentHealth <= 0)
        {
            Die();
            //KillManager.Instance.EnemyKilled(); if there is a killmanager
        }

        AkSoundEngine.PostEvent("BossDamaged", gameObject);//WWISE
    }

    public void Die()
    {
        Debug.Log("Enemy has died!");

        StartCoroutine(WaitAndDestroy(1.5f));  // seconds delay

        AkSoundEngine.PostEvent("BossDeath", gameObject);//WWISE
        //yield return new WaitForSeconds(3f);
        // Activate the door instead of loading credits
        if (doorInteraction != null)
        {
            doorInteraction.ActivateDoor();
        }    
    }
    
    private IEnumerator WaitAndDestroy(float delay)
    {
        yield return new WaitForSeconds(delay);  // Wait for the specified delay
        Destroy(gameObject);  // Destroy the game object after the delay
    }
    public bool IsAlive()
    {
        return currentHealth > 0;
    }
}
