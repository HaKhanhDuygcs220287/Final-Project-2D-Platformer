using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelButton : MonoBehaviour
{
    [Header("Build Index của Level")]
    public int level;

    private Button btn;

    void Start()
    {
        btn = GetComponent<Button>();

        // Mặc định mở Level 1 nếu chưa có dữ liệu
        int reachedLevel = PlayerPrefs.GetInt("LevelReached", 1);

        btn.interactable = (level <= reachedLevel);
    }

    public void LoadLevel()
    {
        SceneManager.LoadScene(level);
    }
}