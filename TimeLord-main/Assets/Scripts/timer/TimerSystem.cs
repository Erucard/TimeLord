using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimerSystem : MonoBehaviour
{
    [SerializeField] private Image uiFill;
    [SerializeField] private TextMeshProUGUI uiText;
    
    [SerializeField] private Image ImageTimerStart; // Image 1 (Default timer bar)
    [SerializeField] private Image ImageTimerEnd; // Image 2 (Used when paused or timer ends)

    public int Duration;
    private int remainingDuration;
    private bool Pause;
    
    private Color originalColor;
    public Color damageFlashColor = new Color(1f, 0.5f, 0f); // Orange
    public Color healFlashColor = new Color(0.5f, 1f, 0.5f); // Light green
    public float healFlashDuration = 0.3f;
    public float flashDuration = 0.3f;
    
    private SpawnManager spawnManager;
    private PauseGame pauseGame; // Reference to PauseGame
    
    private float continuousTimeDrainRate = 0f;
    private bool isBeingDrained = false;

    private void Start()
    {
        spawnManager = FindObjectOfType<SpawnManager>();
        pauseGame = FindObjectOfType<PauseGame>(); // Get reference to PauseGame
        originalColor = uiText.color;
        uiText.color = Color.white; // Ensure its white
        SetTimerImageState(true);   // Show ImageStart and hide ImageEnd at the beginning
        Being(Duration);
    }
    public void SetTimerImageState(bool isRunning)
    {
        if (ImageTimerStart != null && ImageTimerEnd != null)
        {
            ImageTimerStart.gameObject.SetActive(isRunning);
            ImageTimerEnd.gameObject.SetActive(!isRunning);

            // Ensure mutual exclusivity
            if (isRunning && ImageTimerEnd.gameObject.activeSelf)
                ImageTimerEnd.gameObject.SetActive(false);
            else if (!isRunning && ImageTimerStart.gameObject.activeSelf)
                ImageTimerStart.gameObject.SetActive(false);
        }
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            AttemptHealCompanion();
        }
    }
    private IEnumerator FlashHealEffect()
    {
        uiText.color = healFlashColor;
        yield return new WaitForSeconds(healFlashDuration);
        uiText.color = originalColor;
    }
    private void AttemptHealCompanion()
    {
        // Find the companion in the scene
        AICompanion companion = FindObjectOfType<AICompanion>();
        if (companion != null)
        {
            // Reduce timer by 1 second
            remainingDuration = Mathf.Max(0, remainingDuration - 1);

            companion.Heal(10); // Heals 10 points
        
            // Update UI immediately
            uiText.text = $"{remainingDuration / 60:00}:{remainingDuration % 60:00}";
            uiFill.fillAmount = Mathf.InverseLerp(0, Duration, remainingDuration);
        
            // Optional: Play a sound or visual effect
            Debug.Log("Healed companion at cost of 1 second");
        }
        else
        {
            Debug.Log("No companion found to heal");
        }
    }

    private void Being(int Second)
    {
        remainingDuration = Second;
        uiText.color = Color.white; // Reset to white when restarting
        StartCoroutine(UpdateTimer());
    }
    
    public void ReduceTimeContinuous(float rate)
    {
        continuousTimeDrainRate = rate;
        isBeingDrained = true;
    }

    private IEnumerator UpdateTimer()
    {
        while (remainingDuration > 0)
        {
            if (!pauseGame.isPaused) // Use the PauseGame's isPaused state
            {
                uiText.color = isBeingDrained ? damageFlashColor : originalColor;

                if (continuousTimeDrainRate > 0f)
                {
                    remainingDuration -= Mathf.RoundToInt(continuousTimeDrainRate);
                }
                else
                {
                    remainingDuration--;
                }

                remainingDuration = Mathf.Max(0, remainingDuration); // clamp

                uiText.text = $"{remainingDuration / 60:00}:{remainingDuration % 60:00}";
                uiFill.fillAmount = Mathf.InverseLerp(0, Duration, remainingDuration);

                // Reset drain flags
                isBeingDrained = false;
                continuousTimeDrainRate = 0f;

                yield return new WaitForSeconds(1f);
            }

            yield return null;
        }

        // Ensure final update at 0
        uiText.text = $"00:00";
        uiFill.fillAmount = 0f;
        StartCoroutine(FlashRedBeforeLoop());
    }
    private IEnumerator FlashRedBeforeLoop()
    {
        uiText.color = Color.red;
        SetTimerImageState(false); // show "end" image
        Debug.Log("Timer ended. Flashing red...");

        yield return new WaitForSeconds(1f); // short red flash

        OnEnd(); // trigger respawn + restart
    }

    private void OnEnd()
    {
        StartCoroutine(HandleTimerEnd());
    }
    private IEnumerator HandleTimerEnd()
    {
        uiText.color = Color.red;
        SetTimerImageState(false); // Show "ended" image
        Debug.Log("End. Respawning player...");

        if (spawnManager != null)
        {
            spawnManager.RespawnPlayer();
        }

        yield return new WaitForSeconds(2f); // Wait before restarting

        Being(Duration); // Restart timer
        SetTimerImageState(true); // Switch back to normal image
    }
    public void ReduceTime(int seconds)
    {
        remainingDuration -= Mathf.RoundToInt(continuousTimeDrainRate);
        remainingDuration = Mathf.Max(0, remainingDuration);    }
    public void FlashTimerOnDamage()
    {
        StopCoroutine(nameof(FlashTimerColor));
        StartCoroutine(FlashTimerColor());
    }

    private IEnumerator FlashTimerColor()
    {
        uiText.color = damageFlashColor;
        yield return new WaitForSeconds(flashDuration);
        uiText.color = originalColor;
    }
    public void AddTime(int seconds)
    {
        remainingDuration += seconds;
        remainingDuration = Mathf.Min(Duration, remainingDuration); // Clamp to max duration if needed
    }
// Add to TimerSystem class
    public void ResetTimer()
    {
        StopAllCoroutines();
        remainingDuration = Duration;
        uiText.text = $"{remainingDuration / 60:00}:{remainingDuration % 60:00}";
        uiFill.fillAmount = 1f;
        SetTimerImageState(true);
        StartCoroutine(UpdateTimer());
    }
}
