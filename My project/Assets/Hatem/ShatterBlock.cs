using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShatterBlock : MonoBehaviour
{
    public Sprite[] debrisSprites; // Optional: drag 2-3 small rubble sprites from your sheet here
    public int pieceCount = 6;
    public float burstForce = 5f;
    public bool onlyFromBelow = false; // Check true if you only want it to break when headbutted from below

    private bool shattered;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (shattered || !collision.gameObject.CompareTag("Player")) return;

        if (onlyFromBelow && collision.contacts[0].normal.y < 0.5f)
            return;

        Shatter();
    }

    void Shatter()
    {
        shattered = true;
        Sprite fallbackSprite = GetComponent<SpriteRenderer>().sprite;
        int order = GetComponent<SpriteRenderer>().sortingOrder;

        for (int i = 0; i < pieceCount; i++)
        {
            GameObject piece = new GameObject("Debris");
            piece.transform.position = transform.position + (Vector3)Random.insideUnitCircle * 0.25f;
            piece.transform.localScale = transform.localScale * Random.Range(0.25f, 0.45f);

            SpriteRenderer sr = piece.AddComponent<SpriteRenderer>();
            sr.sprite = (debrisSprites != null && debrisSprites.Length > 0)
                ? debrisSprites[Random.Range(0, debrisSprites.Length)]
                : fallbackSprite;
            sr.sortingOrder = order;

            Rigidbody2D rb = piece.AddComponent<Rigidbody2D>();
            rb.gravityScale = 2f;
            Vector2 randomDir = new Vector2(Random.Range(-1f, 1f), Random.Range(0.5f, 1.3f)).normalized;
            rb.AddForce(randomDir * burstForce, ForceMode2D.Impulse);
            rb.AddTorque(Random.Range(-180f, 180f));

            Destroy(piece, 1.5f);
        }

        Destroy(gameObject);
    }
}