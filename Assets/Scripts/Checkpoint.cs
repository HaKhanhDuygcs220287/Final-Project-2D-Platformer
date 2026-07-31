using UnityEngine;
using UnityEngine.SceneManagement;

public class Checkpoint : MonoBehaviour
{
    public static Vector2 savedPosition = Vector2.zero;
    public static bool hasCheckpoint = false;

    // Lưu scene mà checkpoint được kích hoạt
    public static string checkpointScene = "";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        savedPosition = collision.transform.position;
        hasCheckpoint = true;

        // Lưu tên scene hiện tại
        checkpointScene = SceneManager.GetActiveScene().name;

        Debug.Log("Checkpoint Saved: " + savedPosition);
        Debug.Log("Scene: " + checkpointScene);

        FallingPlatform.ResetAll();
    }

    // Gọi khi Restart hoặc Next Level
    public static void ResetCheckpoint()
    {
        savedPosition = Vector2.zero;
        hasCheckpoint = false;
        checkpointScene = "";

        Debug.Log("Checkpoint Reset");
    }
}