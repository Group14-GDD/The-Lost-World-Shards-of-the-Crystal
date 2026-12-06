using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Range(0f, 1f)] private float parallaxFactor = 0.3f;

    private Vector3 previousCameraPosition;

    private void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;

        previousCameraPosition = cameraTransform.position;
    }

    private void LateUpdate()
    {
        Vector3 cameraMovement = cameraTransform.position - previousCameraPosition;

        transform.position += new Vector3(
            cameraMovement.x * parallaxFactor,
            cameraMovement.y * parallaxFactor,
            0f
        );

        previousCameraPosition = cameraTransform.position;
    }
}