using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class AskarFallingRock : MonoBehaviour
{
    public float warningTime = 2.0f;
    public float gravity = 2.0f;

    private Rigidbody2D rb;
    private Collider2D col;
    private Animator anim;
    private Vector3 startPos;
    private bool started = false;
    private bool falling = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        startPos = transform.position;
    }

    public void StartFall()
    {
        if (started) return;
        started = true;
        StartCoroutine(FallSequence());
    }

    IEnumerator FallSequence()
    {
        if (anim != null)
            anim.Play("rock_warning");

        float t = 0f;
        while (t < warningTime)
        {
            transform.position = startPos + new Vector3(Random.Range(-0.06f, 0.06f), 0f, 0f);
            t += Time.deltaTime;
            yield return null;
        }
        transform.position = startPos;

        falling = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = gravity;

        if (anim != null)
            anim.Play("rock_fall");
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (!falling) return;

        if (other.gameObject.CompareTag("Player"))
        {
            AskarLevelManager lm = FindObjectOfType<AskarLevelManager>();
            if (lm != null)
                lm.RespawnPlayer();

            ShatterAndDestroy();
        }
        else
        {
            ShatterAndDestroy();
        }
    }

    void ShatterAndDestroy()
    {
        falling = false;
        rb.velocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        col.enabled = false;

        if (anim != null)
            anim.Play("rock_impact");

        Destroy(gameObject, 0.45f);
    }
}