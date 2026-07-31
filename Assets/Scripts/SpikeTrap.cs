using System.Collections;
using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    [Header("Movement")]
    public float moveDistance = 3f;      // Độ cao Spike lao lên
    public float moveSpeed = 12f;        // Tốc độ lao lên
    public float downSpeed = 6f;         // Tốc độ đi xuống

    [Header("Timing")]
    public float stayTime = 0.5f;        // Thời gian đứng trên

    private Vector3 startPos;
    private Vector3 targetPos;

    private bool isActivated = false;

    void Start()
    {
        startPos = transform.position;
        targetPos = startPos + Vector3.up * moveDistance;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        if (isActivated)
            return;

        StartCoroutine(Attack());
    }

    private IEnumerator Attack()
    {
        isActivated = true;

        // Lao lên
        while (Vector3.Distance(transform.position, targetPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPos,
                moveSpeed * Time.deltaTime);

            yield return null;
        }

        transform.position = targetPos;

        // Đứng trên một lúc
        yield return new WaitForSeconds(stayTime);

        // Đi xuống
        while (Vector3.Distance(transform.position, startPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                startPos,
                downSpeed * Time.deltaTime);

            yield return null;
        }

        transform.position = startPos;

        // Chờ một chút mới cho kích hoạt lại
        yield return new WaitForSeconds(0.2f);

        isActivated = false;
    }
}