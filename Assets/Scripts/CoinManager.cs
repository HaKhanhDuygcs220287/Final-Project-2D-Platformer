using TMPro;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    [Header("UI")]
    public TMP_Text coinText;

    [Header("Score")]
    public int currentCoins = 0;   // Điểm hiện tại
    public int totalCoins = 0;     // Tổng điểm của màn (set trong Inspector)

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Không tự đếm Coin nữa
        UpdateUI();
    }

    // amount = số điểm cộng thêm
    public void AddCoin(int amount)
    {
        currentCoins += amount;

        if (currentCoins > totalCoins)
            currentCoins = totalCoins;

        UpdateUI();
    }

    public void ResetCoins()
    {
        currentCoins = 0;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (coinText != null)
            coinText.text = currentCoins + " / " + totalCoins;
    }
}