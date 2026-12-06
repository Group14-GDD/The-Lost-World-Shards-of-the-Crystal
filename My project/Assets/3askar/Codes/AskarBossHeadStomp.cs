using UnityEngine;

public class AskarBossHeadStomp : MonoBehaviour
{
    public int stompDamage = 2;
    public float bounceForce = 10f;
    public float stompCooldown = 0.6f;

    private float nextStompTime = 0f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (Time.time < nextStompTime) return;

        Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();
        if (playerRb != null && playerRb.velocity.y <= 0.1f)
        {
            nextStompTime = Time.time + stompCooldown;

            playerRb.velocity = new Vector2(playerRb.velocity.x, bounceForce);

            transform.parent.SendMessage("TakeDamage", stompDamage, SendMessageOptions.DontRequireReceiver);
        }
    }
}