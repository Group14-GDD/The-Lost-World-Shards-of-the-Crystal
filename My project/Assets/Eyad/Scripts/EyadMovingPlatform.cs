using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class EyadMovingPlatform : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 3f;

    private Rigidbody2D rb;
    private Vector2 posA;
    private Vector2 posB;
    private Vector2 target;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        posA = pointA != null ? (Vector2)pointA.position : rb.position;
        posB = pointB != null ? (Vector2)pointB.position : rb.position;
        target = posB;
    }

    void FixedUpdate()
    {
        Vector2 nextPos = Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);
        rb.MovePosition(nextPos);

        if (Vector2.Distance(nextPos, target) < 0.05f)
            target = (target == posA) ? posB : posA;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
            col.transform.SetParent(transform);
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
            col.transform.SetParent(null);
    }
}