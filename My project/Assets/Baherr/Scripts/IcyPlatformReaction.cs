using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IcyPlatformReaction : MonoBehaviour
{
    public float shakeAmount = 0.03f;
    public float shakeDuration = 0.2f;
    public bool fallsAfterShake = false;
    public float fallDelay = 0.4f;
    public float respawnDelay = 2.5f;

    private Vector3 startLocalPosition;
    private Vector2 startWorldPosition;
    private float startRotation;
    private Rigidbody2D rb;
    private bool triggered;

    void Start()
    {
        startLocalPosition = transform.localPosition;
        rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            startWorldPosition = rb.position;
            startRotation = rb.rotation;
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (!triggered && other.gameObject.CompareTag("Player"))
            StartCoroutine(React());
    }

    IEnumerator React()
    {
        triggered = true;
        float timer = 0f;

        while (timer < shakeDuration)
        {
            Vector2 offset = Random.insideUnitCircle * shakeAmount;
            transform.localPosition = startLocalPosition + (Vector3)offset;
            timer += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = startLocalPosition;

        if (fallsAfterShake && rb != null)
        {
            yield return new WaitForSeconds(fallDelay);

            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 1f;

            yield return new WaitForSeconds(respawnDelay);

            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.position = startWorldPosition;
            rb.rotation = startRotation;
            triggered = false;
        }
    }
}
