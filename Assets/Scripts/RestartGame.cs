using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartGame : MonoBehaviour
{
    public void LoadCurrentScene()
    {
        Time.timeScale = 1;
        Checkpoint.ResetCheckpoint();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}