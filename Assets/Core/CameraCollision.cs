using UnityEngine;

public class CameraCollision : MonoBehaviour
{
    public Transform player;
    public float smoothSpeed = 0.125f;
    public float minDistance = 2.0f;
    public float maxDistance = 5.0f;
    public float collisionOffset = 0.2f;
    public LayerMask collisionLayer;

    private Vector3 desiredPosition;
    private Vector3 currentVelocity;
    private Vector3 defaultOffset;
    private float currentDistance;

    void Start()
    {
        defaultOffset = transform.position - player.position;
        currentDistance = defaultOffset.magnitude;
    }

    void LateUpdate()
    {
        if (player == null) return;

        Vector3 directionToCamera = defaultOffset.normalized;
        float targetDistance = defaultOffset.magnitude;

        RaycastHit hit;
        if (Physics.SphereCast(player.position, 0.2f, directionToCamera, out hit, maxDistance, collisionLayer))
        {
            targetDistance = Mathf.Clamp(hit.distance - collisionOffset, minDistance, maxDistance);
        }
        else
        {
            targetDistance = defaultOffset.magnitude;
        }

        currentDistance = Mathf.Lerp(currentDistance, targetDistance, Time.deltaTime * 5f);

        desiredPosition = player.position + directionToCamera * currentDistance;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref currentVelocity, smoothSpeed);

        transform.LookAt(player.position);
    }
}
