using UnityEngine;
using UnityEngine.Tilemaps;
using TMPro;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Color foregroundColor = Color.white;

    public Color ForegroundColor => foregroundColor;
    public int TimeLoopCount { get; private set; } = 0;

    private GameObject player;
    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && spawnPoint != null)
        {
            player.transform.position = spawnPoint.position;
        }

        AkSoundEngine.RegisterGameObj(gameObject);
    }
    public static class SpawnManagerEvents
    {
        public static System.Action<int> OnTimeLoop;
        public static void TriggerTimeLoop(int loopCount) => OnTimeLoop?.Invoke(loopCount);
    }
    public void ResetTimeLoop()
    {
        TimeLoopCount = 0;
        SpawnManagerEvents.OnTimeLoop?.Invoke(TimeLoopCount);
    }
    public void ResetToLoop(int loopCount)
    {
        TimeLoopCount = loopCount;
        SpawnManagerEvents.TriggerTimeLoop(TimeLoopCount);
    }
    public void IncrementLoop()
    {
        TimeLoopCount++;
        SpawnManagerEvents.TriggerTimeLoop(TimeLoopCount);
    }
    
    public void RespawnPlayer()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        if (player != null && spawnPoint != null)
        {
            // Reset movement state before moving
            PlayerMovement movement = player.GetComponent<PlayerMovement>();
            if (movement != null)
            {
                movement.ResetMovementState();
            }

            // Reset physics
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }
        
            // Move player
            player.transform.position = spawnPoint.position;
        
            // Increment loop counter
            TimeLoopCount++;
            Debug.Log($"Player respawned. Time Loop Count: {TimeLoopCount}");
            SpawnManagerEvents.TriggerTimeLoop(TimeLoopCount);
        }

        AkSoundEngine.PostEvent("PlayerInit", gameObject); // WWISE
    }
    public void SetSpawnPoint(Vector3 newSpawnPoint)
    {
        if (spawnPoint == null)
        {
            Debug.LogError("SpawnPoint transform is not assigned!");
            return;
        }
        spawnPoint.position = newSpawnPoint;
    
        // Don't move player immediately here - just set the spawn point
        AkSoundEngine.PostEvent("Checkpoint", gameObject);
    }
}