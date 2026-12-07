using UnityEngine;

public class DeathZone : MonoBehaviour
{
    [Tooltip("Fallback point if ZoneProgressionManager is not in the scene.")]
    public Transform respawnPoint; 

    private Vector3 defaultSpawn;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            defaultSpawn = player.transform.position;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (ZoneProgressionManager.Instance != null)
        {
            ZoneProgressionManager.Instance.RespawnPlayerInCurrentZone();
        }
        else
        {
            other.transform.position = (respawnPoint != null) ? respawnPoint.position : defaultSpawn;
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null) rb.velocity = Vector2.zero;
        }
    }
}