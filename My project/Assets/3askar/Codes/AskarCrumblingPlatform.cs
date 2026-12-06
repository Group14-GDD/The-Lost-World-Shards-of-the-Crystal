using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class AskarCrumblingPlatform : MonoBehaviour
{
    public float fallDelay = 1.5f;     // Falls 1.5 seconds after Hunter lands on it
    public float respawnDelay = 4.0f;  // Reforms after 4 seconds for the boss fight

    private Rigidbody2D rb;
    private Collider2D col;
    private SpriteRenderer sr;
    private Animator anim;
    private Vector3 startPos;
    private bool triggered = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        startPos = transform.position;
        ResetPlatform();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Trigger only when Player lands on TOP of the platform
        if (!triggered && collision.gameObject.CompareTag("Player") && collision.contacts[0].normal.y < -0.5f)
        {
            triggered = true;
            StartCoroutine(CrumbleRoutine());
        }
    }

    IEnumerator CrumbleRoutine()
    {
        if (anim != null)
            anim.SetTrigger("Crumble");

        float elapsed = 0f;
        while (elapsed < fallDelay)
        {
            transform.position = startPos + new Vector3(Random.Range(-0.04f, 0.04f), 0f, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = startPos;

        // Drop the platform
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 2.5f;
        col.enabled = false;

        yield return new WaitForSeconds(1.2f);
        sr.enabled = false;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.velocity = Vector2.zero;

        // Respawn so the boss arena remains playable
        yield return new WaitForSeconds(respawnDelay);
        ResetPlatform();
    }

    void ResetPlatform()
    {
        triggered = false;
        transform.position = startPos;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
        col.enabled = true;
        sr.enabled = true;

        if (anim != null)
        {
            anim.Rebind();
            anim.Update(0f);
        }
    }
}