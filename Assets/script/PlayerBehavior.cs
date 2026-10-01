using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBehavior : MonoBehaviour
{
    

    
    InputAction upButton;
    InputAction downButton;
    InputAction leftButton;
    InputAction rightButton;

    AudioSource myCDPlayer;
    Collider playerCollider;

    Vector3 startPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        upButton = InputSystem.actions.FindAction("Up");
        downButton = InputSystem.actions.FindAction("Down");
        leftButton = InputSystem.actions.FindAction("Left");
        rightButton = InputSystem.actions.FindAction("Right");

        myCDPlayer = GetComponent<AudioSource>();

        startPosition = transform.position;

        playerCollider = GetComponent<Collider>();

    }

    // Update is called once per frame
    void Update()
    {
        Vector3 playerPosition = transform.position;

        if (upButton.IsPressed()) {

            playerPosition.y += 8 * Time.deltaTime; //time since last scene frame indipendent
            Debug.Log("go up");
        }

        if (downButton.IsPressed())
        {

            playerPosition.y -= 8 * Time.deltaTime; //time since last scene frame indipendent
            Debug.Log("go down");
        }

        if (leftButton.IsPressed())
        {

            playerPosition.x -= 8 * Time.deltaTime; //time since last scene frame indipendent
            Debug.Log("go up");
        }

        if (rightButton.IsPressed())
        {

            playerPosition.x += 8 * Time.deltaTime; //time since last scene frame indipendent
            Debug.Log("go up");
        }

        Camera cam = Camera.main;

        Vector3 bottomLeft =
            cam.ViewportToWorldPoint(new Vector3(0, 0, 0));

        Vector3 topRight =
            cam.ViewportToWorldPoint(new Vector3(1, 1, 0));

        //Collider playerCollider = GetComponent<Collider>();




        //float halfWidth = playerCollider.bounds.extents.x;
        //float halfHeight = playerCollider.bounds.extents.y;

        //playerPosition.x = Mathf.Clamp(
        //    playerPosition.x,
        //    bottomLeft.x + halfWidth,
        //    topRight.x - halfWidth
        //);

        //playerPosition.y = Mathf.Clamp(
        //    playerPosition.y,
        //    bottomLeft.y + halfHeight,
        //    topRight.y - halfHeight
        //);

        if (playerPosition.x <= bottomLeft.x ||
        playerPosition.x >= topRight.x ||
        playerPosition.y <= bottomLeft.y ||
        playerPosition.y >= topRight.y)
        {
            playerPosition = startPosition;
        }

        transform.position = playerPosition;

        transform.position = playerPosition;
    }


    void OnTriggerEnter(Collider other)
    {
        myCDPlayer.Play();
        Debug.Log("touched something");

        if (other.CompareTag("obstacle"))
        {
            transform.position = startPosition;
            myCDPlayer.Play();
            Debug.Log("Hit obstacle!");

         
        }
    }
}
