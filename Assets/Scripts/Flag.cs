using UnityEngine;

public class Flag : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Có vật chạm Flag: " + collision.name);

        if (collision.CompareTag("Player"))
        {
            Debug.Log("PLAYER CHẠM FLAG");

            if (TimerManager.Instance != null)
            {
                Debug.Log("Stop Timer");
                TimerManager.Instance.StopTimer();
            }

            if (VictoryManager.Instance != null)
            {
                Debug.Log("Show Victory");
                VictoryManager.Instance.ShowVictory();
            }
            else
            {
                Debug.LogError("VictoryManager.Instance NULL");
            }
        }
    }
}