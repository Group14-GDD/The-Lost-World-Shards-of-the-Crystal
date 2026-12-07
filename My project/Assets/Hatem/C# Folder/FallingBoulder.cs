using UnityEngine;

public class FallingBoulder : MonoBehaviour
{
    public float detectionWidth = 2f;
    public float detectionDepth = 12f;
    public float fallGravity = 1.5f;
    public int damage = 1;
    public Sprite shatteredSprite;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool hasFallen = false;
    private bool hasBroken = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void Update()
    {
        if (hasFallen) return;

        Vector2 boxCenter = (Vector2)transform.position + Vector2.down * (detectionDepth * 0.5f);
        Vector2 boxSize = new Vector2(detectionWidth, detectionDepth);

        Collider2D[] hits = Physics2D.OverlapBoxAll(boxCenter, boxSize, 0f);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].CompareTag("Player"))
            {
                hasFallen = true;
                rb.bodyType = RigidbodyType2D.Dynamic;
                rb.gravityScale = fallGravity;
                break;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!hasFallen || hasBroken) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth health = collision.gameObject.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(damage);
            }

            BreakIntoPieces();
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            BreakIntoPieces();
        }
    }

    void BreakIntoPieces()
    {
        hasBroken = true;
        rb.bodyType = RigidbodyType2D.Static;
        GetComponent<Collider2D>().enabled = false;

        if (shatteredSprite != null)
        {
            sr.sprite = shatteredSprite;
        }

        Destroy(gameObject, 1f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 boxCenter = transform.position + Vector3.down * (detectionDepth * 0.5f);
        Gizmos.DrawWireCube(boxCenter, new Vector3(detectionWidth, detectionDepth, 0f));
    }
}