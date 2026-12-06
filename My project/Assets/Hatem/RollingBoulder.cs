using UnityEngine;

public class RollingBoulder : MonoBehaviour
{
    public float rollSpeed = 6f;
    public float enemyKnockbackForce = 12f;

    private Rigidbody2D rb;
    private bool isRolling = false;
    private float rollDirection = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
    }

    void FixedUpdate()
    {
        if (isRolling)
        {
            rb.velocity = new Vector2(rollDirection * rollSpeed, rb.velocity.y);
            transform.Rotate(0f, 0f, -rollDirection * rollSpeed * 50f * Time.fixedDeltaTime);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // 1. Hunter pushes the stone to start it rolling
        if (!isRolling && collision.gameObject.CompareTag("Player"))
        {
            rollDirection = (transform.position.x >= collision.transform.position.x) ? 1f : -1f;
            isRolling = true;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        // 2. Rolling stone hits the Crystal Guard and shoves it toward the spikes
        if (isRolling && collision.gameObject.CompareTag("Enemy"))
        {
            CrystalGuardAI guard = collision.gameObject.GetComponent<CrystalGuardAI>();
            if (guard != null)
            {
                guard.ApplyKnockback(new Vector2(rollDirection * enemyKnockbackForce, 3f), 0.7f);
            }
            else
            {
                Rigidbody2D enemyRb = collision.gameObject.GetComponent<Rigidbody2D>();
                if (enemyRb != null)
                    enemyRb.velocity = new Vector2(rollDirection * enemyKnockbackForce, 3f);
            }
        }
    }
}