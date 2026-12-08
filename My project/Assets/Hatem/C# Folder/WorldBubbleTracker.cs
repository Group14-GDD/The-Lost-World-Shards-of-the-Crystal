using UnityEngine;

public class WorldBubbleTracker : MonoBehaviour
{
    public Transform target; 
    public Vector3 worldOffset = new Vector3(0f, 2.3f, 0f); 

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

        Vector3 screenPos = mainCam.WorldToScreenPoint(target.position + worldOffset);
        rectTransform.position = screenPos;
    }
}