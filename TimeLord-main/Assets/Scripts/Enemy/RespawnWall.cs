using UnityEngine;

public class RespawnWall : MonoBehaviour
{
    private SpawnManager spawnManager;

    private void Start()
    {
        spawnManager = FindObjectOfType<SpawnManager>();
        if (spawnManager == null)
        {
            Debug.LogError("SpawnManager not found in scene!");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (spawnManager != null)
            {
                spawnManager.RespawnPlayer();
            }
        }
    }
}