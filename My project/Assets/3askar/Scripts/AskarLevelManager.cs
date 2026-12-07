using UnityEngine;

public class AskarLevelManager : MonoBehaviour
{
    public GameObject CurrentCheckpoint;

    public void RespawnPlayer()
    {
        if (CurrentCheckpoint == null) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.velocity = Vector2.zero;

            player.transform.position = CurrentCheckpoint.transform.position;
        }
    }
}