using UnityEngine;

public class ChasingHazard : MonoBehaviour
{
    public Transform player;
    public Transform targetposition;

    public float normalSpeed = 3f;
    public float chaseSpeed = 5f;

    public float detectionDistance = 5f;
    public float escapeDistance = 8f;

    Vector3 startPosition;
    bool goingToTarget = true;
    bool isChasing = false;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        // 玩家靠近，开始追
        if (!isChasing && distance <= detectionDistance)
        {
            isChasing = true;
            Debug.Log("Hazard started chasing!");
        }

        // 追玩家
        if (isChasing)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                player.position,
                chaseSpeed * Time.deltaTime
            );

            // 玩家成功甩开
            if (distance >= escapeDistance)
            {
                isChasing = false;
                MoveToRandomPosition();
                Debug.Log("Player escaped!");
            }

            return;
        }

        // 平时：起点 ↔ targetposition
        if (goingToTarget)
        {
            transform.position = Vector3.MoveTowards(transform.position,targetposition.position,normalSpeed * Time.deltaTime);

            if (transform.position == targetposition.position)
            {
                goingToTarget = false;
            }
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position,startPosition,normalSpeed * Time.deltaTime);

            if (transform.position == startPosition)
            {
                goingToTarget = true;
            }
        }
    }

    void MoveToRandomPosition()
    {
        Camera cam = Camera.main;

        Vector3 bottomLeft = cam.ViewportToWorldPoint(
            new Vector3(0, 0, 0)
        );

        Vector3 topRight = cam.ViewportToWorldPoint(
            new Vector3(1, 1, 0)
        );

        float randomX = Random.Range(
            bottomLeft.x,
            topRight.x
        );

        float randomY = Random.Range(
            bottomLeft.y,
            topRight.y
        );

        transform.position = new Vector3(
            randomX,
            randomY,
            transform.position.z
        );
    }

    public void ResetHazard()
    {
        isChasing = false;
        goingToTarget = true;

        MoveToRandomPosition();

   
        startPosition = transform.position;
    }
}