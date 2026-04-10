using UnityEngine;

public class Pet : MonoBehaviour
{
    public Transform target;
    public float maxSpeed = 6f;
    public float distancing = 5f;
    public float rotSpeed = 4f;

    public float acceleration = 4f;
    private Vector3 currentVelocity = Vector3.zero;

    void LateUpdate()
    {
        Vector3 direction = new Vector3(target.position.x,
                                        transform.position.y,
                                        target.position.z);

        Vector3 lookatTarget = direction - transform.position;

        transform.rotation = Quaternion.Slerp(transform.rotation,
                                              Quaternion.LookRotation(lookatTarget),
                                              Time.deltaTime * rotSpeed);

        float distance = Vector3.Distance(direction, transform.position);

        if (distance > distancing)
        {
            Vector3 desiredVelocity = (direction - transform.position).normalized * maxSpeed;

            currentVelocity = Vector3.Lerp(currentVelocity, desiredVelocity, Time.deltaTime * acceleration);

            transform.position += currentVelocity * Time.deltaTime;
        }
        else
        {
            currentVelocity = Vector3.Lerp(currentVelocity, Vector3.zero, Time.deltaTime * acceleration);
            transform.position += currentVelocity * Time.deltaTime;
        }
    }
}
