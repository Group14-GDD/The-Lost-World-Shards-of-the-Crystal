using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AskarFinalBoss : MonoBehaviour
{
    public Transform player;
    public Transform shootingPoint;
    public GameObject bulletPrefab;
    public BoxCollider2D bossPlatform;

    public int health = 7;
    public float moveSpeed = 2.5f;
    public float stopDistance = 5.5f;
    public float attackCooldown = 2f;
    public float bulletSpeed = 7f;
    public float stompBounceForce = 10f;
    public float edgePadding = 0.6f;
    public float flickerDuration = 0.08f;
    public float hitEffectDuration = 0.45f;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Collider2D bossCollider;
    private Color originalColor;
    private float nextAttackTime = 0f;
    private bool isDead = false;
    private bool facingLeft = true;
    private int lastHitId = -1;
    private Coroutine hitRoutine;

    private string runBoolParam = "";
    private string speedFloatParam = "";
    private string attackTriggerParam = "";
    private HashSet<GameObject> ownBullets = new HashSet<GameObject>();

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        bossCollider = GetComponent<Collider2D>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        if (anim != null)
        {
            foreach (AnimatorControllerParameter p in anim.parameters)
            {
                string lower = p.name.ToLower();
                if (p.type == AnimatorControllerParameterType.Bool && (lower.Contains("run") || lower.Contains("walk") || lower.Contains("move")))
                    runBoolParam = p.name;
                else if (p.type == AnimatorControllerParameterType.Float && (lower.Contains("speed") || lower.Contains("move")))
                    speedFloatParam = p.name;
                else if (p.type == AnimatorControllerParameterType.Trigger && (lower.Contains("attack") || lower.Contains("shoot")))
                    attackTriggerParam = p.name;
            }
        }
    }

    void Update()
    {
        if (isDead || player == null) return;

        if (bossPlatform != null)
        {
            Bounds b = bossPlatform.bounds;
            bool playerOnPlatform = player.position.x >= b.min.x && player.position.x <= b.max.x
                                 && player.position.y >= b.max.y - 0.5f && player.position.y <= b.max.y + 4f;
            if (!playerOnPlatform)
            {
                StopMoving();
                return;
            }
        }

        facingLeft = player.position.x < transform.position.x;

        float dist = Mathf.Abs(player.position.x - transform.position.x);

        if (dist > stopDistance)
        {
            float dir = facingLeft ? -1f : 1f;
            rb.velocity = new Vector2(dir * moveSpeed, rb.velocity.y);
            SetMovingAnim(true);
        }
        else
        {
            StopMoving();
            if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                StartCoroutine(ShootRoutine());
            }
        }
    }

    void LateUpdate()
    {
        if (spriteRenderer != null)
            spriteRenderer.flipX = facingLeft;

        if (shootingPoint != null)
        {
            Vector3 sp = shootingPoint.localPosition;
            sp.x = Mathf.Abs(sp.x) * (facingLeft ? -1f : 1f);
            shootingPoint.localPosition = sp;
        }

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

    void SetMovingAnim(bool moving)
    {
        if (anim == null) return;
        if (!string.IsNullOrEmpty(runBoolParam))
            anim.SetBool(runBoolParam, moving);
        if (!string.IsNullOrEmpty(speedFloatParam))
            anim.SetFloat(speedFloatParam, moving ? moveSpeed : 0f);
    }

    void StopMoving()
    {
        rb.velocity = new Vector2(0f, rb.velocity.y);
        SetMovingAnim(false);
    }

    IEnumerator ShootRoutine()
    {
        if (anim != null && !string.IsNullOrEmpty(attackTriggerParam))
            anim.SetTrigger(attackTriggerParam);

        yield return new WaitForSeconds(0.25f);

        if (isDead || bulletPrefab == null) yield break;

        float dir = facingLeft ? -1f : 1f;
        Vector3 spawnPos = shootingPoint != null ? shootingPoint.position : transform.position + Vector3.right * (dir * 1.1f);

        GameObject bullet = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
        bullet.name = "BossEnergyOrb";
        bullet.tag = "Untagged";
        ownBullets.Add(bullet);

        Collider2D bulletCol = bullet.GetComponent<Collider2D>();
        if (bulletCol != null)
        {
            bulletCol.enabled = false;
            bulletCol.isTrigger = true;
        }

        foreach (MonoBehaviour mb in bullet.GetComponents<MonoBehaviour>())
        {
            mb.enabled = false;
            Destroy(mb);
        }

        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        if (bulletRb != null)
        {
            bulletRb.bodyType = RigidbodyType2D.Kinematic;
            bulletRb.constraints = RigidbodyConstraints2D.FreezeRotation;
            bulletRb.velocity = Vector2.zero;
        }

        SpriteRenderer sr = bullet.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingLayerName = "foreground";
            sr.sortingOrder = 10;
            sr.color = new Color(1f, 0.25f, 0.9f, 1f);
            sr.flipX = facingLeft;
        }

        yield return null;

        if (isDead || bullet == null) yield break;

        if (bulletCol != null)
        {
            bulletCol.enabled = true;
            if (bossCollider != null)
                Physics2D.IgnoreCollision(bossCollider, bulletCol);
        }

        AskarBossProjectile proj = bullet.AddComponent<AskarBossProjectile>();
        proj.direction = dir;
        proj.speed = bulletSpeed;
        proj.damage = 1;

        Destroy(bullet, 4f);
    }

    public void TakeDamage(float damage)
    {
        TakeDamage(Mathf.RoundToInt(damage));
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        health -= damage;

        if (hitRoutine != null)
            StopCoroutine(hitRoutine);
        hitRoutine = StartCoroutine(HitFeedback());

        if (health <= 0)
        {
            isDead = true;
            StopMoving();
            if (hitRoutine != null)
                StopCoroutine(hitRoutine);
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = true;
                spriteRenderer.color = Color.red;
            }
            GameObject levelMgr = GameObject.Find("LevelManager");
            if (levelMgr != null)
                levelMgr.SendMessage("OnBossDefeated", SendMessageOptions.DontRequireReceiver);
            Destroy(gameObject, 0.4f);
        }
    }

    IEnumerator HitFeedback()
    {
        if (spriteRenderer == null) yield break;

        spriteRenderer.color = Color.red;
        float elapsed = 0f;

        while (elapsed < hitEffectDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(flickerDuration);
            elapsed += flickerDuration;
        }

        spriteRenderer.enabled = true;
        spriteRenderer.color = originalColor;
        hitRoutine = null;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;
        if (ownBullets.Contains(collision.gameObject)) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
            bool landedOnTop = collision.transform.position.y > transform.position.y + 0.5f;

            if (landedOnTop && playerRb != null)
            {
                playerRb.velocity = new Vector2(playerRb.velocity.x, stompBounceForce);
                TakeDamage(2);
            }
        }
        else if (collision.gameObject.name.ToLower().Contains("bullet"))
        {
            RegisterBulletHit(collision.gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;
        if (ownBullets.Contains(other.gameObject)) return;
        if (other.GetComponent<AskarBossProjectile>() != null) return;

        if (other.CompareTag("PlayerBullet") || other.CompareTag("Weapon") || other.name.ToLower().Contains("bullet"))
        {
            RegisterBulletHit(other.gameObject);
        }
    }

    void RegisterBulletHit(GameObject bulletObj)
    {
        int id = bulletObj.GetInstanceID();
        if (id == lastHitId) return;
        lastHitId = id;

        TakeDamage(1);
        Destroy(bulletObj);
    }
}

public class AskarBossProjectile : MonoBehaviour
{
    public int damage = 1;
    public float speed = 7f;
    public float direction = -1f;

    private bool hasHit = false;

    void Update()
    {
        transform.position += Vector3.right * direction * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;

        if (other.CompareTag("Player") || other.GetComponentInParent<HunterStats>() != null)
        {
            hasHit = true;
            other.SendMessageUpwards("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
            Destroy(gameObject);
        }
    }
}