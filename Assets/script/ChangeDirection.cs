using UnityEngine;

public class ChangeDirection : MonoBehaviour
{
    public Transform targetposition;

    Vector3 startPosition;

    float speed = 5f;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
    
        if (speed > 0)
        {
            transform.position = Vector3.MoveTowards(transform.position,targetposition.position,speed * Time.deltaTime);


            if (transform.position == targetposition.position)
            {
                speed = -5f;
            }
        }

       
        else
        {
            transform.position = Vector3.MoveTowards(transform.position,startPosition, -speed * Time.deltaTime);

        
            if (transform.position == startPosition)
            {
                speed = 5f;
            }
        }
    }
}