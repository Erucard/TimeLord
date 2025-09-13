using UnityEngine;

namespace player
{
    public class TakeDamage : MonoBehaviour
    {
        public PlayerHealth playerHealth;
        public EnemyAI2D enemy;

        public void DoDamage(int damage)
        {
            playerHealth.TakeDamage(enemy.attackDamage);
            //playerHealth.currentHealth-= enemy.attackDamage;
            Debug.Log("is doing" + enemy.attackDamage);
        }
    }
}
