using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float speed = 2f;
    public Transform[] points;

    private int i;

    void Start()
    {
        // Nếu không gán Points, tự động tìm child làm points
        if (points == null || points.Length == 0)
        {
            points = GetComponentsInChildren<Transform>();
            // Loại bỏ parent transform, chỉ lấy children
            if (points.Length > 1)
            {
                System.Collections.Generic.List<Transform> childList = new System.Collections.Generic.List<Transform>();
                for (int j = 1; j < points.Length; j++) // Bỏ index 0 (parent)
                {
                    childList.Add(points[j]);
                }
                points = childList.ToArray();
            }

            if (points == null || points.Length == 0)
            {
                Debug.LogError($"MovingPlatform '{gameObject.name}': No points assigned and no child objects found!");
                enabled = false;
                return;
            }

            Debug.Log($"MovingPlatform '{gameObject.name}': Auto-found {points.Length} child points");
        }
        
        transform.position = points[0].position;
    }

    void Update()
    {
        if (points == null || points.Length == 0)
            return;

        if (i >= points.Length)
        {
            i = 0;
        }

        if (Vector2.Distance(transform.position, points[i].position) < 0.01f)
        {
            i++;
            if (i >= points.Length)
            {
                i = 0;
            }
        }

        transform.position = Vector2.MoveTowards(transform.position, points[i].position, speed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}