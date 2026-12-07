using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HunterBullet : MonoBehaviour
{
    public float speed;
    public ABShooting player;
    public int damage;

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private float timer = 0;
    private float lifeTime = 2;

    void Start()
    {
        player = FindObjectOfType<ABShooting>();
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        if (player != null && player.sr != null && sr != null)
        {
            sr.flipX = player.sr.flipX;
        }
    }

    void Update()
    {
        if (rb != null)
        {
            if (sr != null && sr.flipX)
            {
                rb.velocity = new Vector2(-speed, rb.velocity.y);
            }
            else
            {
                rb.velocity = new Vector2(speed, rb.velocity.y);
            }
        }

        if ((timer += Time.deltaTime) >= lifeTime)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            int finalDamage = damage > 0 ? damage : 1;

            AskarFinalBoss finalBoss = other.GetComponentInParent<AskarFinalBoss>();
            if (finalBoss != null)
            {
                finalBoss.TakeDamage(finalDamage);
                Destroy(gameObject);
                return;
            }

            EyadCrystalGuard crystalGuard = other.GetComponentInParent<EyadCrystalGuard>();
            if (crystalGuard != null)
            {
                crystalGuard.TakeDamage(finalDamage);
                Destroy(gameObject);
                return;
            }

            EnemyController enemyController = other.GetComponentInParent<EnemyController>();
            if (enemyController != null)
            {
                enemyController.EnemyTakeDamage(finalDamage);
                Destroy(gameObject);
                return;
            }

            Destroy(gameObject);
        }
    }
}