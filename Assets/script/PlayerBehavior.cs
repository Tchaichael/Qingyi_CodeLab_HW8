using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody), typeof(AudioSource))]
public class PlayerBehavior : MonoBehaviour
{
    private const float FinishLine = 0.96f;

    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private GameObject[] hearts;

    private InputAction up;
    private InputAction down;
    private InputAction left;
    private InputAction right;
    private Rigidbody playerBody;
    private AudioSource hitSound;
    private Camera gameCamera;
    private Vector3 spawnPosition;
    private bool finished;
    private int lives;
    private double lastHitTime = double.NegativeInfinity;

    private void Awake()
    {
        up = InputSystem.actions.FindAction("Player/Up", throwIfNotFound: true);
        down = InputSystem.actions.FindAction("Player/down", throwIfNotFound: true);
        left = InputSystem.actions.FindAction("Player/Left", throwIfNotFound: true);
        right = InputSystem.actions.FindAction("Player/Right", throwIfNotFound: true);
        playerBody = GetComponent<Rigidbody>();
        hitSound = GetComponent<AudioSource>();
        gameCamera = Camera.main;
        spawnPosition = playerBody.position;
        lives = hearts.Length;
    }

    private void FixedUpdate()
    {
        if (finished)
        {
            return;
        }

        // Check the position after the previous physics step has handled overlaps.
        if (gameCamera.WorldToViewportPoint(playerBody.position).y >= FinishLine)
        {
            finished = true;
            SceneManager.LoadScene("EndScene");
            return;
        }

        MovePlayer();
    }

    private void MovePlayer()
    {
        float horizontal = (right.IsPressed() ? 1f : 0f) - (left.IsPressed() ? 1f : 0f);
        float vertical = (up.IsPressed() ? 1f : 0f) - (down.IsPressed() ? 1f : 0f);
        Vector3 movement = new Vector3(horizontal, vertical, 0f);
        Vector3 nextPosition = playerBody.position + movement * (moveSpeed * Time.fixedDeltaTime);

        if (IsOutsidePlayArea(nextPosition))
        {
            Respawn();
            return;
        }

        playerBody.MovePosition(nextPosition);
    }

    private bool IsOutsidePlayArea(Vector3 position)
    {
        Vector3 viewport = gameCamera.WorldToViewportPoint(position);
        return viewport.x <= 0f || viewport.x >= 1f || viewport.y <= 0f || viewport.y >= 1f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (finished || !other.TryGetComponent<AsteroidBehavior>(out _))
        {
            return;
        }

        // Overlapping several hazards in the same physics step costs one life.
        double hitTime = Time.fixedTimeAsDouble;
        if (hitTime == lastHitTime)
        {
            return;
        }

        lastHitTime = hitTime;
        LoseLife();
    }

    private void LoseLife()
    {
        lives--;
        hearts[lives].SetActive(false);
        hitSound.Play();

        if (lives == 0)
        {
            finished = true;
            SceneManager.LoadScene("DefeatScene");
            return;
        }

        Respawn();
    }

    private void Respawn()
    {
        playerBody.position = spawnPosition;
    }
}
