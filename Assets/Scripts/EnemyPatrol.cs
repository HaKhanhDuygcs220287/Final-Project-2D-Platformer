using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrol Points")]
    public Transform point1;
    public Transform point2;

    [Header("Movement")]
    public float speed = 2f;

    private int currentTarget = 1;

    void FixedUpdate()
    {
        if (point1 == null || point2 == null)
            return;

        Transform target = currentTarget == 0 ? point1 : point2;

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            speed * Time.fixedDeltaTime);

        float dir = target.position.x - transform.position.x;

        Flip(dir);

        if (Vector2.Distance(transform.position, target.position) < 0.05f)
        {
            currentTarget = currentTarget == 0 ? 1 : 0;
        }
    }

    void Flip(float dir)
    {
        Vector3 scale = transform.localScale;

        if (dir > 0)
            scale.x = Mathf.Abs(scale.x);      // nhìn sang phải
        else if (dir < 0)
            scale.x = -Mathf.Abs(scale.x);     // nhìn sang trái

        transform.localScale = scale;
    }
}