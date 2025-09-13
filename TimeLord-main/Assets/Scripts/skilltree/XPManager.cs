using MoreMountains.Tools;
using UnityEngine;

public class XPManager : MonoBehaviour
{
    public static XPManager Instance { get; private set; }

    [Header("XP Settings")]
    public int currentXP = 0;
    public int xpToNextLevel = 99; // Adjust this value as needed
    public int availableSkillPoints = 0;
    public Canvas skillTreeCanvas;
    
    public MMProgressBar progressBar;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddXP(int amount)
    {
        currentXP += amount;
        Debug.Log($"Gained {amount} XP. Total XP: {currentXP}/{xpToNextLevel}");
        if (currentXP >= xpToNextLevel) { LevelUp(); }
        UpdateUI();
    }

    private void LevelUp()
    {
        currentXP = 0;
        availableSkillPoints++;
        Debug.Log("LEVEL UP! Skill point available. Total skill points: " + availableSkillPoints);
        skillTreeCanvas.enabled = true;
        Debug.Log("skill canvas has been actived");

        // add visual/audio feedback here
    }

    public bool TryUseSkillPoint()
    {
        if (availableSkillPoints > 0)
        {
            availableSkillPoints--;
            Debug.Log("Skill point used. Remaining: " + availableSkillPoints);
            return true;
        }
        
        Debug.Log("No skill points available");
        return false;
    }
    public void RefundSkillPoint()
    {
        availableSkillPoints++;
        Debug.Log("Skill point refunded. Total: " + availableSkillPoints);
        // Optionally update UI if needed:
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (progressBar != null)
        {
            progressBar.UpdateBar(currentXP, 0,xpToNextLevel, true);
            //progressBar = GainXP();
            // what the fuck is this
        }
    }
}