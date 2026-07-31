using System.Collections;
using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    public float timeBeforeFall = 1f;
    
    private static int currentLevel = -1;
    private bool shouldFall = true;
    private bool isDisabled = false;

    void Start()
    {
        int activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        
        // Nếu đổi màn, reset state
        if (activeScene != currentLevel)
        {
            currentLevel = activeScene;
        }

        // Random lần đầu
        shouldFall = Random.value > 0.5f;
        isDisabled = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (shouldFall && !isDisabled)
            {
                Debug.Log($"[FALL] {gameObject.name} is falling!");
                StopAllCoroutines();
                gameObject.AddComponent<Rigidbody2D>();
                
                // Disable parent IMMEDIATELY
                if (transform.parent != null)
                {
                    transform.parent.gameObject.SetActive(false);
                    isDisabled = true;
                    Debug.Log($"[FALL] {gameObject.name} parent disabled immediately");
                }
            }
        }
    }

    public void ResetThisPlatform()
    {
        if (this == null) return;

        Debug.Log($"[RESET] Resetting {gameObject.name}");

        // Dừng hết coroutine
        StopAllCoroutines();

        // Debug parent
        if (transform.parent == null)
        {
            Debug.LogWarning($"[RESET] {gameObject.name} has NO PARENT!");
        }
        else
        {
            Debug.Log($"[RESET] {gameObject.name} parent: {transform.parent.name}, active: {transform.parent.gameObject.activeSelf}");

            // TRƯỚC TIÊN: Bật lại parent (rất quan trọng!)
            if (!transform.parent.gameObject.activeSelf)
            {
                transform.parent.gameObject.SetActive(true);
                Debug.Log($"[RESET] ✅ {gameObject.name} parent ENABLED");
            }
            else
            {
                Debug.Log($"[RESET] ℹ️ {gameObject.name} parent already active");
            }
        }

        // SAU ĐÓ: Xóa Rigidbody
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Destroy(rb);
            Debug.Log($"[RESET] {gameObject.name} Rigidbody destroyed");
        }

        // Reset state
        isDisabled = false;
        shouldFall = Random.value > 0.5f;
        Debug.Log($"[RESET] {gameObject.name} reset complete. shouldFall={shouldFall}");
    }

    public static void ResetAll()
    {
        Debug.Log("===== [RESET ALL] Called! =====");
        
        // Tìm tất cả FallingPlatform (active + inactive)
        FallingPlatform[] allPlatforms = FindObjectsByType<FallingPlatform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        
        Debug.Log($"[RESET ALL] Found {allPlatforms.Length} FallingPlatforms");

        if (allPlatforms.Length == 0)
        {
            Debug.LogWarning("[RESET ALL] No FallingPlatforms found in scene!");
            return;
        }

        foreach (FallingPlatform platform in allPlatforms)
        {
            if (platform != null)
            {
                Debug.Log($"[RESET ALL] Resetting {platform.gameObject.name}");
                platform.ResetThisPlatform();
            }
        }

        Debug.Log("===== [RESET ALL] Complete! =====");
    }
}