using UnityEngine;

public class CrackDrain : MonoBehaviour
{
    public float radius = 5f;
    public float timeDrainRate = 2f; // Lose 2 seconds per second
    private Transform player;
    private TimerSystem timer;
    private bool isPlayerInZone;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        timer = FindObjectOfType<TimerSystem>();
    }

    private void Update()
    {
        if (player == null || timer == null) return;

        float distance = Vector3.Distance(transform.position, player.position);
        bool insideNow = distance <= radius;

        if (insideNow)
        {
            timer.ReduceTimeContinuous(timeDrainRate);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}