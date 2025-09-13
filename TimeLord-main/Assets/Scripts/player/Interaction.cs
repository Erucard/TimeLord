using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interaction : MonoBehaviour
{
    public Outline outline; // Reference to the Outline script
    public float interactRange = 2f; // How close the player needs to be
    private Transform player;
    private bool isPlayerNear = false;

    private TimerSystem timerSystem;
    public float cooldownTime = 3f;
    private float lastInteractTime = -Mathf.Infinity;

    void Start()
    {
        if (outline != null)
            outline.enabled = false; // Disable outline by default

        player = GameObject.FindGameObjectWithTag("Player").transform;
        timerSystem = FindObjectOfType<TimerSystem>(); // Find the timer system in the scene
    }

    void Update()
    {
        float distance = Vector2.Distance(transform.position, player.position);
        bool wasPlayerNear = isPlayerNear;
        isPlayerNear = distance <= interactRange;

        // Enable or disable outline based on distance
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

        // Interact input
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            if (Time.time >= lastInteractTime + cooldownTime)
            {
                Debug.Log("E was pressed to interact.");
                lastInteractTime = Time.time;

                if (timerSystem != null)
                {
                    timerSystem.AddTime(6);

                    AkSoundEngine.PostEvent("SmallClock", gameObject);//WWISE
                }
            }
            else
            {
                Debug.Log("Interaction on cooldown.");
            }
        }
    }

    // Gizmo to visualize the interaction range
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}