using System.Collections;
using UnityEngine;

public class CrumblingPlatformZ4 : MonoBehaviour
{
    [Header("Timings")]
    [Tooltip("How long after Hunter steps on the platform before it shakes.")]
    public float delayBeforeShake = 0.2f;
    [Tooltip("How long it shakes before falling.")]
    public float shakeDuration = 0.8f;
    [Tooltip("How long it stays invisible before reforming.")]
    public float respawnTime = 3.0f;

    [Header("Physics & Shake")]
    public float shakeIntensity = 0.05f;
    [Tooltip("Downward fall speed when it collapses.")]
    public float fallSpeed = 8.0f;

    [Header("Visuals & FX")]
    [Tooltip("Optional Particle System for falling rubble/dust.")]
    public ParticleSystem dustParticles;

    private Vector3 originalPosition;
    private SpriteRenderer sr;
    private Collider2D col;
    private bool isCrumbling = false;

    void Start()
    {
        originalPosition = transform.position;
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Only trigger when Hunter lands on TOP of the platform
        if (collision.gameObject.CompareTag("Player") && !isCrumbling)
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y < -0.5f)
                {
                    StartCoroutine(CrumbleSequence());
                    break;
                }
            }
        }
    }

    IEnumerator CrumbleSequence()
    {
        isCrumbling = true;

        yield return new WaitForSeconds(delayBeforeShake);

        // 1. SHAKE & DUST FX
        if (dustParticles != null) dustParticles.Play();

        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            float offsetX = Random.Range(-1f, 1f) * shakeIntensity;
            float offsetY = Random.Range(-1f, 1f) * shakeIntensity;
            transform.position = originalPosition + new Vector3(offsetX, offsetY, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = originalPosition;

        // 2. FALL & FADE OUT
        if (col != null) col.enabled = false;

        elapsed = 0f;
        float fallDuration = 1.0f;
        while (elapsed < fallDuration)
        {
            transform.position += Vector3.down * fallSpeed * Time.deltaTime;
            if (sr != null)
            {
                Color color = sr.color;
                color.a = Mathf.Lerp(1f, 0f, elapsed / fallDuration);
                sr.color = color;
            }
            elapsed += Time.deltaTime;
            yield return null;
        }

        // 3. WAIT WHILE HIDDEN
        if (sr != null)
        {
            Color c = sr.color;
            c.a = 0f;
            sr.color = c;
        }

        yield return new WaitForSeconds(respawnTime);

        // 4. REFORM AT ORIGINAL POSITION
        transform.position = originalPosition;

        elapsed = 0f;
        float fadeDuration = 0.5f;
        while (elapsed < fadeDuration)
        {
            if (sr != null)
            {
                Color color = sr.color;
                color.a = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
                sr.color = color;
            }
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (sr != null)
        {
            Color c = sr.color;
            c.a = 1f;
            sr.color = c;
        }
        if (col != null) col.enabled = true;
        isCrumbling = false;
    }
}