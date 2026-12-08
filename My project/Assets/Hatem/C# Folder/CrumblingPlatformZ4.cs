using System.Collections;
using UnityEngine;

public class CrumblingPlatformZ4 : MonoBehaviour
{
   
    public float delayBeforeShake = 0.2f;
    public float shakeDuration = 0.8f;
    public float respawnTime = 3.0f;
    public float shakeIntensity = 0.05f;
    public float fallSpeed = 8.0f;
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

        if (sr != null)
        {
            Color c = sr.color;
            c.a = 0f;
            sr.color = c;
        }

        yield return new WaitForSeconds(respawnTime);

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