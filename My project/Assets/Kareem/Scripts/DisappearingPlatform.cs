using System.Collections;
using UnityEngine;

public class DisappearingPlatform : MonoBehaviour
{
    [SerializeField] private float delayBeforeDisappear = 0.8f;
    [SerializeField] private float flickerDuration = 0.8f;
    [SerializeField] private float flickerInterval = 0.1f;
    [SerializeField] private float timeUntilReappear = 3f;

    private Collider2D platformCollider;
    private SpriteRenderer[] renderers;
    private bool isDisappearing;

    private void Awake()
    {
        platformCollider = GetComponent<Collider2D>();
        renderers = GetComponentsInChildren<SpriteRenderer>(true);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDisappearing || !collision.gameObject.CompareTag("Player"))
            return;

        Rigidbody2D hunterRb = collision.gameObject.GetComponent<Rigidbody2D>();

        if (hunterRb == null || hunterRb.velocity.y > 0.1f)
            return;

        StartCoroutine(DisappearAndReappear());
    }

    private IEnumerator DisappearAndReappear()
    {
        isDisappearing = true;

        yield return new WaitForSeconds(delayBeforeDisappear);

        float elapsed = 0f;
        bool visible = true;

        while (elapsed < flickerDuration)
        {
            visible = !visible;

            foreach (SpriteRenderer sprite in renderers)
                sprite.enabled = visible;

            yield return new WaitForSeconds(flickerInterval);
            elapsed += flickerInterval;
        }

        // Ensure it is invisible and no longer solid.
        foreach (SpriteRenderer sprite in renderers)
            sprite.enabled = false;

        platformCollider.enabled = false;

        yield return new WaitForSeconds(timeUntilReappear);

        foreach (SpriteRenderer sprite in renderers)
            sprite.enabled = true;

        platformCollider.enabled = true;
        isDisappearing = false;
    }
}