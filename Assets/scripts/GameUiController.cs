using UnityEngine;
using TMPro;

public class UIController : MonoBehaviour
{
    public static UIController Instance;

    [Header("UI Text")]
    public TMP_Text deerCollectedText;
    public TMP_Text wolvesKilledText;
    public TMP_Text healthText;

    [Header("References")]
    public PlayerHealth playerHealth;

    [Header("Stats")]
    public int deerCollected;
    public int wolvesKilled;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateAllUI();
    }

    private void Update()
    {
        UpdateHealthUI();
    }

    public void AddDeerCollected(int amount = 1)
    {
        deerCollected += amount;
        UpdateDeerUI();
    }

    public void AddWolfKilled(int amount = 1)
    {
        wolvesKilled += amount;
        UpdateWolvesUI();
    }

    public void UpdateAllUI()
    {
        UpdateDeerUI();
        UpdateWolvesUI();
        UpdateHealthUI();
    }

    private void UpdateDeerUI()
    {
        if (deerCollectedText != null)
            deerCollectedText.text = "" + deerCollected;
    }

    private void UpdateWolvesUI()
    {
        if (wolvesKilledText != null)
            wolvesKilledText.text = "" + wolvesKilled;
    }

    private void UpdateHealthUI()
    {
        if (healthText == null || playerHealth == null)
            return;

        healthText.text = "" + playerHealth.currentHealth;

        if (playerHealth.currentHealth <= playerHealth.maxHealth * 0.25f)
            healthText.color = Color.red;
        else
            healthText.color = Color.white;
    }
}