using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Tooltip("UI container for pause menu contents")]
    public GameObject container;
    [Tooltip("Name of the child object to auto-find if container is not assigned")]
    public string containerName = "Container";

    private bool isPaused = false;
    public static bool gameEnded = false;
    public static bool IsPaused { get; private set; }

    void OnValidate()
    {
        if (container == null && !string.IsNullOrEmpty(containerName))
            container = FindChildByName(transform, containerName);
    }

    void Awake()
    {
        if (container == null)
            container = FindChildByName(transform, containerName);

        if (container != null)
            container.SetActive(false);
        else
            Debug.LogError($"[PauseMenu] container is not assigned and child object '{containerName}' was not found.");

        gameEnded = false;
        IsPaused = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log($"[PauseMenu] Escape pressed. isPaused={isPaused}, gameEnded={gameEnded}, active={gameObject.activeInHierarchy}, container={(container != null)}");
            if (gameEnded) return;

            TogglePause();
        }
    }

    private GameObject FindChildByName(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name)
                return child.gameObject;

            var result = FindChildByName(child, name);
            if (result != null)
                return result;
        }

        return null;
    }

    private void TogglePause()
    {
        if (isPaused)
            Resume();
        else
            Pause();
    }

    private void Pause()
    {
        if (container != null)
            container.SetActive(true);

        Time.timeScale = 0;
        isPaused = true;
        IsPaused = true;
    }

    public void ResumeButton()
    {
        Resume();
    }

    private void Resume()
    {
        if (container != null)
            container.SetActive(false);

        Time.timeScale = 1;
        isPaused = false;
        IsPaused = false;
    }

    public void MainMenuButton()
    {
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Main Menu");
    }
}