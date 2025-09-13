using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TimeLoopManager : MonoBehaviour
{
    [System.Serializable]
    public class TimeLoopActivation
    {
        public int timeLoop; // The loop in which this activation applies
        public List<GameObject> objectsToActivate;
        public List<GameObject> objectsToDeactivate;
    }

    [SerializeField] private SpawnManager spawnManager;
    [SerializeField] private List<TimeLoopActivation> timeLoopActivations;
    [SerializeField] private string youDiedSceneName = "YouDied";

    private HashSet<int> activatedLoops = new HashSet<int>();

    private void Start()
    {
        ApplyActivations(spawnManager.TimeLoopCount);
    }

    private void OnEnable()
    {
        SpawnManager.SpawnManagerEvents.OnTimeLoop += HandleTimeLoop;
    }

    private void OnDisable()
    {
        SpawnManager.SpawnManagerEvents.OnTimeLoop -= HandleTimeLoop;
    }

    private void HandleTimeLoop(int newLoopCount)
    {
        ApplyActivations(newLoopCount);
        // Check if time loop reached 13
        if (newLoopCount >= 13)
        {
            SceneManager.LoadScene(youDiedSceneName);
        }
    }

    private void ApplyActivations(int loopCount)
    {
        if (activatedLoops.Contains(loopCount)) return;
        activatedLoops.Add(loopCount);

        foreach (var activation in timeLoopActivations)
        {
            if (activation.timeLoop == loopCount)
            {
                foreach (var obj in activation.objectsToActivate)
                {
                    if (obj != null) obj.SetActive(true);
                }

                foreach (var obj in activation.objectsToDeactivate)
                {
                    if (obj != null) obj.SetActive(false);
                }
            }
        }
    }
    // Public method to reset time loop count
    public void ResetTimeLoop()
    {
        if (spawnManager != null)
        {
            spawnManager.ResetTimeLoop();
            activatedLoops.Clear(); // Clear activated loops cache
        }
            // Reset player state
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                PlayerMovement movement = player.GetComponent<PlayerMovement>();
                if (movement != null)
                {
                    movement.ResetMovementState();
                }
            
                // Make sure player isn't in any special state
                player.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            }
    }
}