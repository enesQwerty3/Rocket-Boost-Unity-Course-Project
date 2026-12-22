using UnityEngine;

public class MoveUpAndDown : MonoBehaviour
{
    Vector3 StartPos;
    Vector3 EndPos;
    [SerializeField] Vector3 DistanceVector;
    [SerializeField] float speed = 1f;
    float movementFactor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartPos = transform.position;
        EndPos = StartPos + DistanceVector;
    }

    // Update is called once per frame
    void Update()
    {
        movementFactor = Mathf.PingPong(Time.time * speed, 1f);
        transform.position = Vector3.Lerp(StartPos, EndPos, movementFactor);    
    }

    void FixedUpdate()
    {
            
    }
}
