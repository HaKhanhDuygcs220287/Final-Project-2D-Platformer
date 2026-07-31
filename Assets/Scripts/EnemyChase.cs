using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    public float detectDistance = 5f;
    public float chaseSpeed = 3.5f;

    private Transform player;
    private Player playerScript;

    private Enemy patrol;
    private SpriteRenderer sprite;

    private bool chasing = false;

    void Start()
    {
        patrol = GetComponent<Enemy>();
        sprite = GetComponent<SpriteRenderer>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");

        if (p != null)
        {
            player = p.transform;
            playerScript = p.GetComponent<Player>();
        }
    }

    void Update()
    {
        if (player == null || patrol == null)
            return;

        // =============================
        // PLAYER ĐANG TÀNG HÌNH
        // =============================
        if (playerScript != null && playerScript.IsInvisible)
        {
            if (chasing)
            {
                chasing = false;

                if (patrol.points != null && patrol.points.Length > 0)
                {
                    float nearest = Mathf.Infinity;
                    int nearestIndex = 0;

                    for (int i = 0; i < patrol.points.Length; i++)
                    {
                        float d = Vector2.Distance(
                            transform.position,
                            patrol.points[i].position);

                        if (d < nearest)
                        {
                            nearest = d;
                            nearestIndex = i;
                        }
                    }

                    patrol.currentPoint = nearestIndex;
                }

                patrol.enabled = true;
            }

            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);

        // =============================
        // PLAYER TRONG PHẠM VI
        // =============================
        if (distance <= detectDistance)
        {
            if (!chasing)
            {
                chasing = true;

                if (patrol.enabled)
                    patrol.enabled = false;
            }

            Vector3 target = new Vector3(
                player.position.x,
                transform.position.y,
                transform.position.z);

            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                chaseSpeed * Time.deltaTime);

            if (sprite != null)
                sprite.flipX = player.position.x > transform.position.x;
        }
        // =============================
        // PLAYER RA KHỎI PHẠM VI
        // =============================
        else
        {
            if (chasing)
            {
                chasing = false;

                if (patrol.points == null || patrol.points.Length == 0)
                {
                    patrol.enabled = true;
                    return;
                }

                float nearest = Mathf.Infinity;
                int nearestIndex = 0;

                for (int i = 0; i < patrol.points.Length; i++)
                {
                    float d = Vector2.Distance(
                        transform.position,
                        patrol.points[i].position);

                    if (d < nearest)
                    {
                        nearest = d;
                        nearestIndex = i;
                    }
                }

                patrol.currentPoint = nearestIndex;
                patrol.enabled = true;
            }
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectDistance);
    }
#endif
}