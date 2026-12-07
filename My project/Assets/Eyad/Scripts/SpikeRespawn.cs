using UnityEngine;

public class SpikeRespawn : MonoBehaviour
{
    public Transform respawnPoint;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || respawnPoint == null) return;

        Transform playerRoot = other.transform.root;
        playerRoot.position = respawnPoint.position;

        Rigidbody2D rb = playerRoot.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }
}