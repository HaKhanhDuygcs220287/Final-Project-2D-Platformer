using UnityEngine;

public class Strawberry : MonoBehaviour
{
    public int extraJumpAmount = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        Player player = collision.GetComponent<Player>();

        if (player != null)
        {
            player.GrantExtraJump(extraJumpAmount);
        }

        Destroy(gameObject);
    }
}