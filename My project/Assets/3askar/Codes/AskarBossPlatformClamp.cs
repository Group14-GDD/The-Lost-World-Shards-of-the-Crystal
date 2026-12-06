using UnityEngine;

public class AskarBossPlatformClamp : MonoBehaviour
{
    public BoxCollider2D bossPlatform;
    public float edgePadding = 0.6f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void LateUpdate()
    {
        if (bossPlatform == null) return;

        float minX = bossPlatform.bounds.min.x + edgePadding;
        float maxX = bossPlatform.bounds.max.x - edgePadding;

        Vector3 pos = transform.position;
        if (pos.x < minX || pos.x > maxX)
        {
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            transform.position = pos;

            if (rb != null)
                rb.velocity = new Vector2(0f, rb.velocity.y);
        }
    }
}