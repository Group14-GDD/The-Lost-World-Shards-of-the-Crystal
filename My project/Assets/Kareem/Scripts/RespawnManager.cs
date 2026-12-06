using UnityEngine;

public class RespawnManager : MonoBehaviour
{
    private Vector3 currentRespawnPosition;
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentRespawnPosition = transform.position;
    }

    public void SetCheckpoint(Transform checkpoint)
    {
        currentRespawnPosition = checkpoint.position;
    }

    public void Respawn()
    {
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
        transform.position = currentRespawnPosition;
    }
}