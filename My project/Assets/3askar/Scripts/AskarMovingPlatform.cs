using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class AskarMovingPlatform : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 3f;

    private Rigidbody2D rb;
    private Vector3 posA;
    private Vector3 posB;
    private Vector3 target;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        posA = pointA != null ? pointA.position : transform.position;
        posB = pointB != null ? pointB.position : transform.position;
        target = posB;
    }

    void FixedUpdate()
    {
        Vector3 nextPos = Vector3.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);
        rb.MovePosition(nextPos);

        if (Vector3.Distance(nextPos, target) < 0.05f)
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