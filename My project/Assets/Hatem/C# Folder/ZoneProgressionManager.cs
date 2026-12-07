using UnityEngine;

[System.Serializable]
public class ZoneCheckpointData
{
    public string zoneName = "Zone 1";
    [Tooltip("The same BoxCollider2D used for this zone's camera bounds.")]
    public BoxCollider2D zoneArea;
    [Tooltip("Empty Transform marking the exact safe spawn spot at the start of this zone.")]
    public Transform spawnPoint;
    [Tooltip("Optional invisible wall at the left entrance of this zone that activates once entered.")]
    public GameObject backLockWall;
}

public class ZoneProgressionManager : MonoBehaviour
{
    public static ZoneProgressionManager Instance;

    [Header("Player Reference")]
    public Transform player;

    [Header("Zones (Order: 1 to 4)")]
    public ZoneCheckpointData[] zones;

    private int highestUnlockedZone = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        // Start with all one-way back walls disabled until their zone is reached
        for (int i = 0; i < zones.Length; i++)
        {
            if (zones[i].backLockWall != null)
                zones[i].backLockWall.SetActive(false);
        }

        // Lock Zone 0 (Zone 1) left edge immediately if assigned
        ActivateZone(0);
    }

    void Update()
    {
        if (player == null || zones == null) return;

        for (int i = highestUnlockedZone + 1; i < zones.Length; i++)
        {
            if (zones[i].zoneArea != null && zones[i].zoneArea.OverlapPoint(player.position))
            {
                ActivateZone(i);
                break;
            }
        }
    }

    void ActivateZone(int index)
    {
        if (index < 0 || index >= zones.Length) return;

        highestUnlockedZone = index;

        // Enable the invisible back wall so Hunter cannot return to previous zones
        if (zones[index].backLockWall != null)
            zones[index].backLockWall.SetActive(true);
    }

    public Vector3 GetCurrentSpawnPosition()
    {
        if (zones != null && highestUnlockedZone >= 0 && highestUnlockedZone < zones.Length)
        {
            if (zones[highestUnlockedZone].spawnPoint != null)
                return zones[highestUnlockedZone].spawnPoint.position;
        }
        return player != null ? player.position : Vector3.zero;
    }

    public void RespawnPlayerInCurrentZone()
    {
        if (player == null) return;

        player.position = GetCurrentSpawnPosition();

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.velocity = Vector2.zero;
    }
}