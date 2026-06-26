using UnityEngine;

public class SimpleForwardBackwardCamera : MonoBehaviour
{
    [Header("Movement")]
    public Transform target;
    public float moveSpeed = 2.5f;
    public float minDistance = 2.0f;
    public float maxDistance = 12.0f;

    private bool movingForward;
    private bool movingBackward;

    public void StartMoveForward()
    {
        movingForward = true;
    }

    public void StopMoveForward()
    {
        movingForward = false;
    }

    public void StartMoveBackward()
    {
        movingBackward = true;
    }

    public void StopMoveBackward()
    {
        movingBackward = false;
    }

    private void Update()
    {
        if (target == null)
            return;

        Vector3 directionToTarget = (target.position - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, target.position);

        if (movingForward && distance > minDistance)
        {
            transform.position += directionToTarget * moveSpeed * Time.deltaTime;
        }

        if (movingBackward && distance < maxDistance)
        {
            transform.position -= directionToTarget * moveSpeed * Time.deltaTime;
        }
    }
}