using UnityEngine;

public class EyadHunterBullet : MonoBehaviour
{
    public float speed = 12f;
    public int damage = 1;
    public float lifeTime = 3f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Only apply default speed if ABShooting did not already set left/right velocity
        if (rb != null && rb.velocity == Vector2.zero)
        {
            rb.velocity = transform.right * speed;
        }

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        if (rb == null)
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return;
        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player")) return;

        EyadCrystalGuard guard = other.GetComponentInParent<EyadCrystalGuard>();
        if (guard != null)
        {
            guard.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        other.SendMessageUpwards("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
        Destroy(gameObject);
    }
}