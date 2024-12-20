using UnityEngine;

public class PaperPlane : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float tiltSensitivity = 2.0f; // Adjust sensitivity
    public float forwardSpeed = 5.0f;   // Speed of the plane
    public float maxTiltAngle = 30f;    // Limit tilt angle

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

    }

    // Update is called once per frame
    void Update()
    {
        float tiltX = Input.acceleration.x * tiltSensitivity; // Left/Right tilt
        float tiltZ = -Input.acceleration.y * tiltSensitivity; // Up/Down tilt (inverted for intuitive control)

        // Clamp tilt values to avoid extreme angles
        tiltX = Mathf.Clamp(tiltX, -maxTiltAngle, maxTiltAngle);
        tiltZ = Mathf.Clamp(tiltZ, -maxTiltAngle, maxTiltAngle);

        // Apply rotation based on tilt
        transform.rotation = Quaternion.Euler(tiltZ, 0, -tiltX); // Z-axis for roll, X-axis for pitch
    }

    void FixedUpdate()
    {
        // Move the plane forward
        rb.linearVelocity = transform.forward * forwardSpeed;
    }
}
