using UnityEngine;

public class Orange : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            player.ActivateSpeedBoost();
        }

        Destroy(gameObject);
    }
}
