using UnityEngine;

[System.Serializable]
public class ZoneRegion
{
    public string zoneTitle = "ZONE 1 — THE SHATTERED ARCHES";
    public BoxCollider2D cameraBounds;
    [HideInInspector] public bool bannerShown = false;
}

public class ZoneCameraConfiner : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public ZoneTitleBanner titleBanner;

    [Header("All Zones (In Order: 1 to 4)")]
    public ZoneRegion[] zones;

    [Header("Camera Glide Settings")]
    [Tooltip("Higher = snappier follow; lower (4-6) = smooth cinematic glide between zones.")]
    public float smoothSpeed = 6f;
    public Vector3 offset = new Vector3(0f, 0.5f, -10f);

    private Camera cam;
    private int currentZoneIndex = -1;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void LateUpdate()
    {
        if (player == null || zones == null || zones.Length == 0) return;

        // Detect which zone box Hunter is currently standing inside
        for (int i = 0; i < zones.Length; i++)
        {
            if (zones[i].cameraBounds != null && zones[i].cameraBounds.OverlapPoint(player.position))
            {
                if (currentZoneIndex != i)
                {
                    currentZoneIndex = i;
                    OnEnterZone(zones[i]);
                }
                break;
            }
        }

        Vector3 targetPos = player.position + offset;

        // Clamp camera strictly inside the active zone's bounds
        if (currentZoneIndex >= 0 && zones[currentZoneIndex].cameraBounds != null)
        {
            Bounds b = zones[currentZoneIndex].cameraBounds.bounds;
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;

            float minX = b.min.x + halfWidth;
            float maxX = b.max.x - halfWidth;
            float minY = b.min.y + halfHeight;
            float maxY = b.max.y - halfHeight;

            targetPos.x = (minX <= maxX) ? Mathf.Clamp(targetPos.x, minX, maxX) : b.center.x;
            targetPos.y = (minY <= maxY) ? Mathf.Clamp(targetPos.y, minY, maxY) : b.center.y;
        }

        targetPos.z = offset.z;
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);
    }

    void OnEnterZone(ZoneRegion zone)
    {
        if (!zone.bannerShown && titleBanner != null && !string.IsNullOrEmpty(zone.zoneTitle))
        {
            zone.bannerShown = true;
            titleBanner.ShowBanner(zone.zoneTitle);
        }
    }
}