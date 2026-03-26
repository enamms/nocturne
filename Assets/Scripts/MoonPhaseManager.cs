using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MoonPhaseManager : MonoBehaviour
{
    public enum MoonPhase { NewMoon, QuarterMoon, HalfMoon, FullMoon }
    public MoonPhase currentPhase;
    public TextMeshProUGUI moonPhaseText; // Assign in Inspector
    public Image moonPhaseImage; // Assign in Inspector
    public Sprite newMoonSprite, quarterMoonSprite, halfMoonSprite, fullMoonSprite; // Assign images in Inspector

    private PlayerHealth playerHealth;
    private PlayerAttack playerAttack;

    void Start()
    {
        playerHealth = FindObjectOfType<PlayerHealth>();
        playerAttack = FindObjectOfType<PlayerAttack>();

        if (playerHealth == null || playerAttack == null)
        {
            Debug.LogError("PlayerHealth or PlayerAttack script not found in the scene!");
            return;
        }

        SetRandomMoonPhase();
        InvokeRepeating(nameof(SetRandomMoonPhase), 20f, 20f); // Change phase every 30 seconds
    }

    void SetRandomMoonPhase()
    {
        MoonPhase previousPhase = currentPhase;
        while (currentPhase == previousPhase) // Ensure a different phase is selected
        {
            currentPhase = (MoonPhase)Random.Range(0, 4);
        }

        Debug.Log("Moon Phase Changed to: " + currentPhase);
        ApplyMoonBuffs();
        UpdateUI();
    }

    void ApplyMoonBuffs()
    {
        // Reset to normal (New Moon)
        playerHealth.healthDrainRate = 1f;
        playerAttack.damageMultiplier = 1f;
        playerHealth.healthPerKill = 10;

        switch (currentPhase)
        {
            case MoonPhase.QuarterMoon:
                playerAttack.damageMultiplier = 1.5f;
                break;
            case MoonPhase.HalfMoon:
                playerAttack.damageMultiplier = 1.5f;
                playerHealth.healthPerKill = 10;
                break;
            case MoonPhase.FullMoon:
                playerAttack.damageMultiplier = 2f;
                playerHealth.healthDrainRate = 0f;
                break;
        }
    }

    void UpdateUI()
    {
        if (moonPhaseText != null)
        {
            moonPhaseText.text = currentPhase.ToString();
        }
        else
        {
            Debug.LogError("Moon Phase Text UI is not assigned!");
        }

        if (moonPhaseImage != null)
        {
            switch (currentPhase)
            {
                case MoonPhase.NewMoon:
                    moonPhaseImage.sprite = newMoonSprite;
                    break;
                case MoonPhase.QuarterMoon:
                    moonPhaseImage.sprite = quarterMoonSprite;
                    break;
                case MoonPhase.HalfMoon:
                    moonPhaseImage.sprite = halfMoonSprite;
                    break;
                case MoonPhase.FullMoon:
                    moonPhaseImage.sprite = fullMoonSprite;
                    break;
            }
        }
        else
        {
            Debug.LogError("Moon Phase Image UI is not assigned!");
        }
    }
}
