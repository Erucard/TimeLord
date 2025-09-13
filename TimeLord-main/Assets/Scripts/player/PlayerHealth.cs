using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace player
{
    public class PlayerHealth : MonoBehaviour
    {
        public int maxHealth = 100;
        public float currentHealth;
        public MMProgressBar healthBar;

        private bool isDead = false;
        private TimerSystem timerSystem;

        void Start()
        {
            currentHealth = maxHealth;
            if (healthBar != null)
            {
                healthBar.UpdateBar01(1f); // full
            }

            // Find the TimerSystem in the scene
            timerSystem = FindObjectOfType<TimerSystem>();
        }

        public void TakeDamage(int amount)
        {
            if (isDead) return;

            //currentHealth -= damage;
            //currentHealth = Mathf.Max(0, currentHealth);

            currentHealth -= amount;
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

            if (healthBar != null)
            {
                float normalizedHealth = (float)currentHealth / maxHealth;
                healthBar.UpdateBar01(normalizedHealth);
            }

            // Subtract 2 seconds from the timer
            if (timerSystem != null)
            {
                timerSystem.ReduceTime(2);
                timerSystem.FlashTimerOnDamage();
            }

            if (currentHealth <= 0)
            {
                Die();
            }

            AkSoundEngine.PostEvent("PlayerDamaged", gameObject);//WWSIE
        }

        void Die()
        {
            isDead = true;

            PlayerMovement movement = GetComponent<PlayerMovement>();
            if (movement != null) movement.enabled = false;

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.simulated = false;
            }

            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
                spriteRenderer.enabled = false;

            Destroy(gameObject);

            AkSoundEngine.PostEvent("PlayerDeath", gameObject);//WWSIE
            AkSoundEngine.PostEvent("GameStop", gameObject);//WWSIE

            SceneManager.LoadScene("YouDied");
        }

        public bool IsAlive()
        {
            return !isDead;
        }
    }
}