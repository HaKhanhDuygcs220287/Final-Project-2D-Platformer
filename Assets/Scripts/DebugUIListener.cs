using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DebugUIListener : MonoBehaviour
{
    public Button button;

    void Start()
    {
        if (button == null)
            button = GetComponent<Button>();

        if (button != null)
        {
            Debug.Log($"DebugUIListener: registering listener on '{gameObject.name}'");
            button.onClick.AddListener(OnClick);
        }
        else
        {
            Debug.LogWarning($"DebugUIListener: no Button found on '{gameObject.name}'");
        }
    }

    void OnClick()
    {
        Debug.Log($"DebugUIListener: '{gameObject.name}' clicked");

        if (VictoryManager.Instance != null)
        {
            Debug.Log("DebugUIListener: calling VictoryManager.RestartLevel()");
            VictoryManager.Instance.RestartLevel();
        }
        else
        {
            Debug.LogWarning("DebugUIListener: VictoryManager.Instance is null - falling back to direct scene reload");
            Time.timeScale = 1f;
            string cur = SceneManager.GetActiveScene().name;
            Debug.Log($"DebugUIListener: Reloading scene directly: {cur}");
            SceneManager.LoadScene(cur);
        }
    }
}
