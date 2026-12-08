using UnityEngine;

public class RollingBoulder : MonoBehaviour
{
    public float rollSpeed = 6f;
    public float enemyKnockbackForce = 12f;
    public Sprite shatteredSprite;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool isRolling = false;
    private bool hasBroken = false;
    private float rollDirection = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
    }

    void FixedUpdate()
    {
        if (isRolling && !hasBroken)
        {
            rb.velocity = new Vector2(rollDirection * rollSpeed, rb.velocity.y);
            transform.Rotate(0f, 0f, -rollDirection * rollSpeed * 50f * Time.fixedDeltaTime);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasBroken) return;

        if (!isRolling && collision.gameObject.CompareTag("Player"))
        {
            rollDirection = (transform.position.x >= collision.transform.position.x) ? 1f : -1f;
            isRolling = true;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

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

    public void Shatter()
    {
        if (hasBroken) return;
        hasBroken = true;
        isRolling = false;

        rb.velocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;
        GetComponent<Collider2D>().enabled = false;
        transform.rotation = Quaternion.identity;

        if (shatteredSprite != null)
        {
            sr.sprite = shatteredSprite;
        }

        Destroy(gameObject, 1f);
    }
}