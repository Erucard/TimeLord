using UnityEngine;

public class SkillTree : MonoBehaviour
{
    // Skill states
    private bool isDashUpgraded = false;
    private bool isCompanionHealthStabilized = false;
    private bool isAttackDamageUpgraded = false;
    private bool isDaggerUnlimited = false;
    
    // References to other components
    private PlayerMovement playerMovement;
    private PlayerAttack playerAttack;
    private AICompanion companion;
    private TimerSystem timerSystem;
    
    // Skill costs
    private const int DASH_UPGRADE_COST = 1;
    private const int TIMER_EXTENSION_COST = 1;
    private const int COMPANION_HEALTH_COST = 1;
    private const int ATTACK_DAMAGE_COST = 1;
    private const int DAGGER_UNLIMITED_COST = 1;

    public Canvas skillTreeCanvas;
    
    private void Awake()
    {
        playerMovement = FindObjectOfType<PlayerMovement>();
        playerAttack = FindObjectOfType<PlayerAttack>();
        companion = FindObjectOfType<AICompanion>();
        timerSystem = FindObjectOfType<TimerSystem>();
    }
    
    private void Update()
    {
        // Keyboard number input for skill selection
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            UnlockSkill("DaggerUnlimited");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            UnlockSkill("AttackDamage");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            UnlockSkill("CompanionHealth");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            UnlockSkill("TimerExtension");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            UnlockSkill("DashUpgrade");
        }
    }
    
    public void UnlockSkill(string skillName)
{
    // Check if the skill is already unlocked and not reusable
    switch (skillName)
    {
        case "DashUpgrade":
            if (isDashUpgraded)
            {
                Debug.Log("Dash already upgraded!");
                return;
            }
            break;

        case "CompanionHealth":
            if (isCompanionHealthStabilized)
            {
                Debug.Log("Companion health already stabilized!");
                return;
            }
            break;

        case "AttackDamage":
            if (isAttackDamageUpgraded)
            {
                Debug.Log("Attack damage already upgraded!");
                return;
            }
            break;

        case "DaggerUnlimited":
            if (isDaggerUnlimited)
            {
                Debug.Log("Unlimited daggers already unlocked!");
                return;
            }
            break;
    }

    // Try to use a skill point
    if (!XPManager.Instance.TryUseSkillPoint())
    {
        Debug.Log("Not enough skill points!");
        return;
    }

    // Apply skill effect
    switch (skillName)
    {
        case "DashUpgrade":
            UpgradeDash();
            isDashUpgraded = true;
            Debug.Log("Dash upgraded to 1 second cooldown!");
            break;

        case "TimerExtension":
            ExtendTimer();
            Debug.Log("Timer extended by 5 seconds!");
            break;

        case "CompanionHealth":
            StabilizeCompanionHealth();
            isCompanionHealthStabilized = true;
            Debug.Log("Companion health stabilized!");
            break;

        case "AttackDamage":
            UpgradeAttackDamage();
            isAttackDamageUpgraded = true;
            Debug.Log("Attack damage increased!");
            break;

        case "DaggerUnlimited":
            UnlockUnlimitedDaggers();
            isDaggerUnlimited = true;
            Debug.Log("Unlimited daggers unlocked!");
            break;

        default:
            Debug.LogWarning($"Unknown skill: {skillName}");
            XPManager.Instance.RefundSkillPoint(); // Refund point for invalid skill
            break;
    }
}

    
    public void UpgradeDash()
    {
        if (playerMovement != null)
        {
            playerMovement.dashCooldownTime = 0.5f; // Set dash cooldown to new seconds
        }

        skillTreeCanvas.enabled = false;
    }
    
    public void ExtendTimer()
    {
        if (timerSystem != null)
        {
            timerSystem.AddTime(20); // Add 20 seconds to the timer
        }
        skillTreeCanvas.enabled = false;
    }
    
    public void StabilizeCompanionHealth()
    {
        if (companion != null)
        {
            // Stop the health degradation coroutine
            companion.StopAllCoroutines();
        }
        skillTreeCanvas.enabled = false;
    }
    
    public void UpgradeAttackDamage()
    {
        if (playerAttack != null)
        {
            playerAttack.attackDamage += 13; // Increase attack damage by 10
        }
        skillTreeCanvas.enabled = false;
    }
    
    public void UnlockUnlimitedDaggers()
    {
        if (playerAttack != null)
        {
            playerAttack.daggerCooldown = 0.1f; // Set dagger cooldown to 0
        }
        skillTreeCanvas.enabled = false;
    }
    
    // Helper methods to check skill status (can be used for UI)
    public bool IsDashUpgraded() => isDashUpgraded;
    public bool IsCompanionHealthStabilized() => isCompanionHealthStabilized;
    public bool IsAttackDamageUpgraded() => isAttackDamageUpgraded;
    public bool IsDaggerUnlimited() => isDaggerUnlimited;
}