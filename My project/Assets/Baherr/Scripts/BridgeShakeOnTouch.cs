using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BridgeShakeOnTouch : MonoBehaviour
{
    public float shakeDuration = 1.5f;
    public float shakeAngle = 2f;
    public float shakeFrequency = 35f;

    private Rigidbody2D rb;
    private bool isShaking;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (isShaking)
            return;

        HunterStats hunter =
            other.collider.GetComponentInParent<HunterStats>();

        if (hunter == null)
            return;

        StartCoroutine(Shake());
    }

    IEnumerator Shake()
    {
        isShaking = true;
        float startRotation = rb.rotation;
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            float angle =
                Mathf.Sin(elapsed * shakeFrequency) * shakeAngle;

            rb.MoveRotation(startRotation + angle);

            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        rb.angularVelocity = 0f;
        rb.MoveRotation(startRotation);
        isShaking = false;
    }
}
