using UnityEngine;

public class WorldBubbleTracker : MonoBehaviour
{
    public Transform target; // Drag HavenGuide here
    public Vector3 worldOffset = new Vector3(0f, 2.3f, 0f); // Height above her head

    private RectTransform rectTransform;
    private Camera mainCam;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        mainCam = Camera.main;
    }

    void LateUpdate()
    {
        if (target == null || mainCam == null) return;

        // Converts HavenGuide's world position above her head into sharp Screen-Space UI coordinates
        Vector3 screenPos = mainCam.WorldToScreenPoint(target.position + worldOffset);
        rectTransform.position = screenPos;
    }
}