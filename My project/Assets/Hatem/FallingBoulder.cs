using UnityEngine;

public class FallingBoulder : MonoBehaviour
{
    public float startDelay = 2f;
    public float fallGravity = 1.2f;
    public Sprite shatteredSprite;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool hasFallen = false;
    private bool hasBroken = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        if (startDelay <= 0f)
        {
            Drop();
        }
        else
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            Invoke(nameof(Drop), startDelay);
        }
    }

    void Drop()
    {
        hasFallen = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = fallGravity;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!hasFallen || hasBroken) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Boulder hit Hunter!");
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
}