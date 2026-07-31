using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevel : MonoBehaviour
{
    public string nextLevelName;
    public int nextLevelValue;

    public void LoadNextLevel()
    {
        PlayerPrefs.SetInt("LevelReached", nextLevelValue);
        Time.timeScale = 1;
        Checkpoint.ResetCheckpoint();
        SceneManager.LoadScene(nextLevelName);
    }
}