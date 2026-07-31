using UnityEngine;
using System.Collections;

public class Durian : MonoBehaviour
{
    public float duration = 3f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        Player player = collision.GetComponent<Player>();

        if (player != null)
        {
            player.ActivateInvincibility();
            player.StartCoroutine(InvincibleEffect(player));
        }

        Destroy(gameObject);
    }

    private IEnumerator InvincibleEffect(Player player)
    {
        Collider2D playerCol = player.GetComponent<Collider2D>();
        SpriteRenderer sprite = player.GetComponent<SpriteRenderer>();

        // Tàng hình (mờ đi)
        if (sprite != null)
        {
            Color color = sprite.color;
            color.a = 0.4f;
            sprite.color = color;
        }

        // Bỏ va chạm với Damage
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Damage");

        foreach (GameObject enemy in enemies)
        {
            Collider2D enemyCol = enemy.GetComponent<Collider2D>();

            if (enemyCol != null)
                Physics2D.IgnoreCollision(playerCol, enemyCol, true);
        }

        yield return new WaitForSeconds(duration);

        // Bật lại va chạm
        enemies = GameObject.FindGameObjectsWithTag("Damage");

        foreach (GameObject enemy in enemies)
        {
            Collider2D enemyCol = enemy.GetComponent<Collider2D>();

            if (enemyCol != null)
                Physics2D.IgnoreCollision(playerCol, enemyCol, false);
        }

        // Hiện lại bình thường
        if (sprite != null)
        {
            Color color = sprite.color;
            color.a = 1f;
            sprite.color = color;
        }
    }
}