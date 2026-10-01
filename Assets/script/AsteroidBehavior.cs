using UnityEngine;


public class AsteroidBehavior : MonoBehaviour
{
    public Transform targetposition;
    Vector3 startPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetposition.position, 5 * Time.deltaTime);

        if (transform.position == targetposition.position)
        {
            transform.position = startPosition;
        }
    }

}
