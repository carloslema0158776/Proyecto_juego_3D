using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float speed = 15f;
    public float turnSpeed = 60f;

    private Rigidbody body;
    private float forwardInput;
    private float horizontalInput;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        forwardInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");
    }

    private void FixedUpdate()
    {
        Vector3 forward = body.rotation * Vector3.forward;
        Vector3 driveVelocity = forward * (speed * forwardInput);
        body.linearVelocity = new Vector3(driveVelocity.x, body.linearVelocity.y, driveVelocity.z);

        float turn = turnSpeed * horizontalInput * Time.fixedDeltaTime;
        body.MoveRotation(Quaternion.AngleAxis(turn, Vector3.up) * body.rotation);
    }
}
