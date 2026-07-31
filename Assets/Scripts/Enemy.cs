using UnityEngine;
using System.Collections.Generic;

public class Enemy : MonoBehaviour
{
    [Header("Patrol")]
    public float speed = 2f;

    [HideInInspector]
    public Transform[] points;

    [HideInInspector]
    public int currentPoint = 0;

    [Header("Chase")]
    public float chaseSpeed = 3.5f;

    private SpriteRenderer spriteRenderer;
    private Transform player;

    private bool isChasing = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

        Transform patrolRoot = transform.parent.Find("PatrolPoints");

        if (patrolRoot == null)
        {
            Debug.LogError("Không tìm thấy PatrolPoints!");
            enabled = false;
            return;
        }

        List<Transform> pointList = new List<Transform>();

        foreach (Transform child in patrolRoot)
            pointList.Add(child);

        if (pointList.Count < 2)
        {
            Debug.LogError("PatrolPoints cần ít nhất 2 Point!");
            enabled = false;
            return;
        }

        points = pointList.ToArray();
        currentPoint = 0;
    }

    void Update()
    {
        if (points == null || points.Length < 2)
            return;

        if (Player.IsInvincible)
        {
            if (isChasing)
                SetChase(false);

            Patrol();
            return;
        }

        if (isChasing && player != null)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        }
    }

    public void SetChase(bool value)
    {
        isChasing = value;
        Debug.Log($"{name} Chase = {value}");
    }

    void Patrol()
    {
        Vector2 target = points[currentPoint].position;

        transform.position = Vector2.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime);

        if (spriteRenderer != null)
            spriteRenderer.flipX = target.x > transform.position.x;

        if (Vector2.Distance(transform.position, target) < 0.05f)
        {
            currentPoint++;

            if (currentPoint >= points.Length)
                currentPoint = 0;
        }
    }

    void ChasePlayer()
    {
        if (player == null)
            return;

        Vector2 target = player.position;

        transform.position = Vector2.MoveTowards(
            transform.position,
            target,
            chaseSpeed * Time.deltaTime);

        if (spriteRenderer != null)
            spriteRenderer.flipX = target.x > transform.position.x;
    }
}