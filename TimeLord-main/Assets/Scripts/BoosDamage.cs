using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using player;
using UnityEngine;

public class BoosDamage : MonoBehaviour
{
    public int damage;
    
    void DealDamage(GameObject dealDamageTo)
    {
        if (dealDamageTo.CompareTag("Player"))
        {
            PlayerHealth playerHealth = dealDamageTo.GetComponent<PlayerHealth>();
            if (playerHealth != null) playerHealth.TakeDamage(damage);
        }
        else if (dealDamageTo.CompareTag("Companion"))
        { 
            AICompanion companion = dealDamageTo.GetComponent<AICompanion>();
           if (companion != null) companion.TakeDamage(damage);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("BOSS COLLIDED WITH: "+collision.gameObject.name);
        if (collision.gameObject.CompareTag("Companion")  || collision.gameObject.CompareTag("Player" ))
        {
            Debug.Log("collided with companion or player");
            DealDamage(collision.gameObject);
        }
    }
}
