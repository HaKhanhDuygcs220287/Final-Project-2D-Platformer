using UnityEngine;

public class ChaseZone : MonoBehaviour
{
    private Enemy enemy;

    private void Start()
    {
        // Tìm ActualEnemy là sibling
        Transform actualEnemy = transform.parent.Find("ActualEnemy");

        if (actualEnemy != null)
        {
            enemy = actualEnemy.GetComponent<Enemy>();
        }

        if (enemy == null)
        {
            Debug.LogError("Không tìm thấy Enemy script trên ActualEnemy!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (enemy == null)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (Player.IsInvincible)
        {
            Debug.Log("Player Enter Chase Zone while invincible: no chase.");
            enemy.SetChase(false);
            return;
        }

        Debug.Log("Player Enter Chase Zone");
        enemy.SetChase(true);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (enemy == null)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (Player.IsInvincible)
        {
            enemy.SetChase(false);
            return;
        }

        enemy.SetChase(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (enemy == null)
            return;

        if (!other.CompareTag("Player"))
            return;

        Debug.Log("Player Exit Chase Zone");
        enemy.SetChase(false);
    }
}