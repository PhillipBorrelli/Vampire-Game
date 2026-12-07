using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] float moveDistance = 3f;
    [SerializeField] float moveSpeed = 2f;

    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float movement = Mathf.PingPong(Time.time * moveSpeed, moveDistance);

        transform.position = startPosition + Vector3.right * movement;
    }
}