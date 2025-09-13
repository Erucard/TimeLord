using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("References")]
    public Outline outline;
    public Transform checkpointSpawnPoint;
    public Animator grandfatherClockAnimator;
    
    [Header("Settings")]
    public float interactRange = 2f;
    public string checkpointID;
    public bool autoActivateOnTouch = false;

    private static HashSet<string> activatedCheckpoints = new HashSet<string>();
    private Transform player;
    private bool isActivated = false;
    private float cooldownTime = 0.5f;
    private float lastInteractTime = -Mathf.Infinity;

    public static void ClearCheckpoints()
    {
        activatedCheckpoints.Clear();
    }

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (outline != null)
            outline.enabled = false;

        // If already activated, disable this checkpoint
        if (activatedCheckpoints.Contains(checkpointID))
        {
            isActivated = true;
            DisableCheckpoint();
        }
    }

    private void Update()
    {
        if (isActivated || player == null || autoActivateOnTouch) return;

        float distance = Vector2.Distance(transform.position, player.position);
        bool isPlayerNear = distance <= interactRange;

        // Toggle outline visibility
        if (outline != null)
            outline.enabled = isPlayerNear;

        // Handle interaction input
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E)) 
        {
            if (Time.time >= lastInteractTime + cooldownTime)
            {
                lastInteractTime = Time.time;
                ActivateCheckpoint();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (autoActivateOnTouch && other.CompareTag("Player") && !isActivated)
        {
            ActivateCheckpoint();
        }
    }

    private void ActivateCheckpoint()
    {
        SpawnManager spawnManager = FindObjectOfType<SpawnManager>();
        if (spawnManager == null || checkpointSpawnPoint == null) return;

        // Set new spawn point
        spawnManager.SetSpawnPoint(checkpointSpawnPoint.position);
        activatedCheckpoints.Add(checkpointID);
        isActivated = true;
        player.transform.position = checkpointSpawnPoint.position; //test

        // Handle visual feedback
        DisableCheckpoint();

        // Reset time loop if needed
        TimeLoopManager timeLoopManager = FindObjectOfType<TimeLoopManager>();
        timeLoopManager?.ResetTimeLoop();

        Debug.Log($"Checkpoint {checkpointID} activated");
    }

    private void DisableCheckpoint()
    {
        if (outline != null)
            outline.enabled = false;

        if (grandfatherClockAnimator != null)
            grandfatherClockAnimator.speed = 0f;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}