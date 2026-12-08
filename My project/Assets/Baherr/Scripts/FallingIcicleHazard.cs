using System.Collections;
using UnityEngine;

public class FallingIcicleHazard : MonoBehaviour
{
    public int damage = 1;
    public float delayBeforeFall = 2f;
    public float fallSpeed = 2f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    public void StartFalling()
    {
        StartCoroutine(FallAfterDelay());
    }

    IEnumerator FallAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeFall);

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.velocity = Vector2.down * fallSpeed;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
    if (rb.bodyType != RigidbodyType2D.Dynamic)
        return;

    HunterStats hunter =
        other.collider.GetComponentInParent<HunterStats>();

    if (hunter != null)
        hunter.TakeDamage(damage);

    Destroy(gameObject);
    }
}