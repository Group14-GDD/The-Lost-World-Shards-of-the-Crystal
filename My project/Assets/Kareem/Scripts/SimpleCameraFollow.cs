using UnityEngine;

public class SimpleCameraFollow : MonoBehaviour
{
    public Transform target;
    [Range(0.01f, 1f)] public float smoothTime = 0.15f;
    public float verticalOffset = 0.5f;

    private Vector3 offset;
    private Vector3 velocity;
    private float startY;
    private float fixedZ;

    private void Start()
    {
        if (target == null) return;

        offset = transform.position - target.position;
        startY = transform.position.y;
        fixedZ = transform.position.z;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPosition = new Vector3(
            target.position.x + offset.x,
            startY + verticalOffset,
            fixedZ
        );

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            smoothTime
        );
    }
}