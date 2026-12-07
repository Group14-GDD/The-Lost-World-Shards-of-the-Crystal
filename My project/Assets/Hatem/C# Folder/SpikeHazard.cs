using UnityEngine;

public class SpikeHazard : MonoBehaviour
{
    [Header("Spike Damage Settings")]
    public int damage = 1;
    public float knockbackForceY = 6f;

    void OnTriggerEnter2D(Collider2D other)
    {
        DamagePlayer(other.gameObject);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        DamagePlayer(other.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        DamagePlayer(collision.gameObject);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        DamagePlayer(collision.gameObject);
    }

    void DamagePlayer(GameObject target)
    {
        if (!target.CompareTag("Player")) return;

        PlayerHealth health = target.GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.TakeDamage(damage);

            // Small upward bounce so Hunter doesn't sit inside the spikes
            Rigidbody2D rb = target.GetComponent<Rigidbody2D>();
            if (rb != null && knockbackForceY > 0f)
            {
                rb.velocity = new Vector2(rb.velocity.x, knockbackForceY);
            }
        }
    }
}