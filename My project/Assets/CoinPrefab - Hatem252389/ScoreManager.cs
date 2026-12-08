using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public int currentCoins = 0;

    public TextMeshProUGUI coinTMPText;
    public Text coinLegacyText;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        UpdateCoinUI();
    }

    public void AddCoins(int amount)
    {
        currentCoins += amount;
        UpdateCoinUI();
    }

    void UpdateCoinUI()
    {
        string display = currentCoins.ToString();

        if (coinTMPText != null)
            coinTMPText.text = display;

        if (coinLegacyText != null)
            coinLegacyText.text = display;
    }
}