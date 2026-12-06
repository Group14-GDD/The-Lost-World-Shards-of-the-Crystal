using UnityEngine;

public class FallRespawn : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        RespawnManager respawnManager =
            other.GetComponent<RespawnManager>();

        if (respawnManager != null)
            respawnManager.Respawn();
    }
}