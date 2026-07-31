using UnityEngine;

public class Coin : MonoBehaviour
{
    public AudioClip coinClip;
    public int coinsToGive = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        // Cộng coin
        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.AddCoin(coinsToGive);
        }
        else
        {
            Debug.LogWarning("Coin.OnTriggerEnter2D: CoinManager.Instance is null. Make sure a CoinManager exists in the scene.");
        }

        // Phát âm thanh (nếu có AudioManager)
        if (coinClip != null)
            AudioSource.PlayClipAtPoint(coinClip, transform.position);

        Destroy(gameObject);
    }
}