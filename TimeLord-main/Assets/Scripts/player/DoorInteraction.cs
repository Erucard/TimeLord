using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorInteraction : MonoBehaviour
{
    public Outline outline; // Reference to the Outline component
    public float interactRange = 2f; // Range for interaction
    private Transform player;
    private bool isPlayerNear = false;
    private bool isInteractable = false; // New flag to track if door can be interacted with

    public float cooldownTime = 2f;
    private float lastInteractTime = -Mathf.Infinity;

    public string winSceneName = "Credits";
    public Animator doorAnimator; // Reference to the Animator component

    void Start()
    {
        if (outline != null)
            outline.enabled = false; // Disable outline initially

        player = GameObject.FindGameObjectWithTag("Player").transform;
        
        // Initialize door to red/uninteractable state
        if (doorAnimator != null)
        {
            doorAnimator.Play("RedState"); // Make sure you have this animation state
        }
    }

    void Update()
    {
        if (!isInteractable) return; // Only allow interaction if door is interactable

        float distance = Vector2.Distance(transform.position, player.position);
        bool wasPlayerNear = isPlayerNear;
        isPlayerNear = distance <= interactRange;

        // Enable or disable outline
        if (isPlayerNear && !wasPlayerNear)
        {
            if (outline != null)
                outline.enabled = true;
        }
        else if (!isPlayerNear && wasPlayerNear)
        {
            if (outline != null)
                outline.enabled = false;
        }

        // Interact with door
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            if (Time.time >= lastInteractTime + cooldownTime)
            {
                Debug.Log("Interacted with door.");
                lastInteractTime = Time.time;

                // Load the "Credits" scene
                SceneManager.LoadScene(winSceneName);
            }
            else
            {
                Debug.Log("Interaction on cooldown.");
            }
        }
    }

    // Call this method to activate the door (from BossHealth script)
    public void ActivateDoor()
    {
        isInteractable = true;
        if (doorAnimator != null)
        {
            doorAnimator.Play("GreenState"); // Make sure you have this animation state
        }
    }

    // Visualize interaction range
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}