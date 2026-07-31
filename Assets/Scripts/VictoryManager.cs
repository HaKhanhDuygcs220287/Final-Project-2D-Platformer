using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VictoryManager : MonoBehaviour
{
    public static VictoryManager Instance;

    [Header("Victory UI")]
    public GameObject victoryPanel;

    public TMP_Text coinResult;
    public TMP_Text timeResult;
    public TMP_Text rankResult;

    [Header("Next Level")]
    public string nextScene;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        EnsureUIInput();
    }

    private void EnsureUIInput()
    {
        if (EventSystem.current == null)
        {
            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
            Debug.Log("VictoryManager: Created EventSystem for UI input.");
        }

        if (victoryPanel != null)
        {
            Canvas canvas = victoryPanel.GetComponentInParent<Canvas>();
            if (canvas == null)
                canvas = FindObjectOfType<Canvas>();

            if (canvas != null)
            {
                GraphicRaycaster raycaster = canvas.GetComponent<GraphicRaycaster>();
                if (raycaster == null)
                {
                    canvas.gameObject.AddComponent<GraphicRaycaster>();
                    Debug.Log("VictoryManager: Added GraphicRaycaster to UI canvas.");
                }
            }
            else
            {
                Debug.LogWarning("VictoryManager: No Canvas found for victory UI.");
            }
        }
    }

    public void ShowVictory()
    {
        Time.timeScale = 0f;

        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        //---------------- Coin ----------------
        int currentCoins = CoinManager.Instance.currentCoins;
        int totalCoins = CoinManager.Instance.totalCoins;

        coinResult.text = "Coins : " + currentCoins + " / " + totalCoins;

        //---------------- Time ----------------
        float time = TimerManager.Instance.GetTime();

        int minute = Mathf.FloorToInt(time / 60f);
        int second = Mathf.FloorToInt(time % 60f);

        timeResult.text = string.Format("Time : {0:00}:{1:00}", minute, second);

        //---------------- Rank ----------------
        rankResult.text = "Rank : " + CalculateRank(
            currentCoins,
            totalCoins,
            time);
    }

    private string CalculateRank(int coin, int total, float time)
    {
        if (total <= 0)
            return "C";

        float percent = (float)coin / total;

        if (percent >= 0.9f && time <= 90f)
            return "S";

        if (percent >= 0.7f && time <= 150f)
            return "A";

        if (percent >= 0.5f)
            return "B";

        return "C";
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        Checkpoint.ResetCheckpoint();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;

        Checkpoint.ResetCheckpoint();

        int currentLevel = SceneManager.GetActiveScene().buildIndex;

        int reachedLevel = PlayerPrefs.GetInt("LevelReached", 1);

        if (reachedLevel <= currentLevel)
        {
            PlayerPrefs.SetInt("LevelReached", currentLevel + 1);
            PlayerPrefs.Save();
        }

        SceneManager.LoadScene(nextScene);
    }
}