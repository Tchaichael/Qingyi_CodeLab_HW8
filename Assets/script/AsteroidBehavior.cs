using UnityEngine;

public class AsteroidBehavior : MonoBehaviour
{
    public enum MovementMode
    {
        Loop,
        Patrol,
        Chase
    }

    private const float DetectionDistance = 5f;
    private const float EscapeDistance = 8f;

    private Vector3 startPosition;
    private Vector3 endPosition;
    private Vector3 destination;
    private float speed;
    private MovementMode mode;
    private Transform player;
    private Camera gameCamera;
    private float chaseSpeed;
    private bool isChasing;

    public void Initialize(Vector3 end, float moveSpeed, MovementMode movementMode)
    {
        startPosition = transform.position;
        endPosition = end;
        destination = end;
        speed = moveSpeed;
        mode = movementMode;
    }

    public void SetChaseTarget(Transform target, Camera camera, float moveSpeed)
    {
        player = target;
        gameCamera = camera;
        chaseSpeed = moveSpeed;
    }

    private void Update()
    {
        if (mode == MovementMode.Chase && TryChasePlayer())
        {
            return;
        }

        MoveAlongRoute();
    }

    private bool TryChasePlayer()
    {
        float distance = Vector3.Distance(transform.position, player.position);
        if (!isChasing && distance <= DetectionDistance)
        {
            isChasing = true;
            Debug.Log("Hazard started chasing!");
        }

        if (!isChasing)
        {
            return false;
        }

        transform.position = Vector3.MoveTowards(
            transform.position, player.position, chaseSpeed * Time.deltaTime);

        if (distance >= EscapeDistance)
        {
            isChasing = false;
            MoveToRandomPosition();
            Debug.Log("Player escaped!");
        }

        return true;
    }

    private void MoveToRandomPosition()
    {
        Vector3 bottomLeft = gameCamera.ViewportToWorldPoint(Vector3.zero);
        Vector3 topRight = gameCamera.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));
        float x = Random.Range(bottomLeft.x, topRight.x);
        float y = Random.Range(bottomLeft.y, topRight.y);
        transform.position = new Vector3(x, y, transform.position.z);
    }

    private void MoveAlongRoute()
    {
        transform.position = Vector3.MoveTowards(
            transform.position, destination, speed * Time.deltaTime);

        if (transform.position != destination)
        {
            return;
        }

        if (mode == MovementMode.Loop)
        {
            transform.position = startPosition;
        }
        else
        {
            destination = destination == endPosition ? startPosition : endPosition;
        }
    }
}
