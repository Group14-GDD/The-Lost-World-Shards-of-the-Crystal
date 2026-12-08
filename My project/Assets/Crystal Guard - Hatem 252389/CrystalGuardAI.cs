using System.Collections;
using UnityEngine;

public class CrystalGuardAI : MonoBehaviour
{
    public int maxHealth = 6;
    public float moveSpeed = 1.6f;

    public float detectionRange = 8f;
    public float attackRange = 2.4f;
    public float attackCooldown = 2.5f;
    public float blockDuration = 1.5f;
    public float blockChance = 0.45f;

    public Transform attackPoint;
    public float attackRadius = 1.3f;
    public int attackDamage = 2;
    public LayerMask playerLayer;

    private Transform player;
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;

    private int currentHealth;
    private bool isFacingRight = true;
    private bool isBusy = false;
    private bool isBlocking = false;
    private bool isKnockedBack = false;
    private float nextAttackTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;

        FindPlayer();
        Flip(false);
    }

    void FindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        if (player == null)
        {
            FindPlayer();

            if (player == null)
                return;
        }

        if (isBusy || isKnockedBack)
            return;

        float distanceToPlayer =
            Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange)
        {
            StopMoving();
            FacePlayer();

            if (Time.time >= nextAttackTime)
            {
                if (Random.value < blockChance)
                    StartCoroutine(BlockStance());
                else
                    StartCoroutine(PerformHeavySlam());
            }
        }
        else if (distanceToPlayer <= detectionRange)
        {
            ChasePlayer();
        }
        else
        {
            GuardIdle();
        }
    }

    void GuardIdle()
    {
        StopMoving();

        if (player != null)
            FacePlayer();
    }

    void ChasePlayer()
    {
        anim.SetBool("isWalking", true);

        bool playerIsRight = player.position.x > transform.position.x;
        Flip(playerIsRight);

        rb.velocity = new Vector2(
            (playerIsRight ? 1f : -1f) * moveSpeed,
            rb.velocity.y
        );
    }

    void StopMoving()
    {
        anim.SetBool("isWalking", false);
        rb.velocity = new Vector2(0f, rb.velocity.y);
    }

    void FacePlayer()
    {
        Flip(player.position.x > transform.position.x);
    }

    IEnumerator PerformHeavySlam()
    {
        isBusy = true;
        StopMoving();
        FacePlayer();

        anim.SetTrigger("attack");

        yield return new WaitForSeconds(0.28f);

        Vector2 hitOrigin = attackPoint != null
            ? (Vector2)attackPoint.position
            : (Vector2)transform.position +
              new Vector2(isFacingRight ? 1.2f : -1.2f, -0.2f);

        Collider2D hitPlayer =
            Physics2D.OverlapCircle(hitOrigin, attackRadius, playerLayer);

        if (hitPlayer != null)
        {
            HunterStats hunterStats =
                hitPlayer.GetComponentInParent<HunterStats>();

            if (hunterStats != null)
            {
                hunterStats.TakeDamage(attackDamage);
                Debug.Log("Crystal Guard damaged Hunter.");
            }
            else
            {
                Debug.LogWarning(
                    "Attack hit a collider, but HunterStats was not found."
                );
            }
        }

        yield return new WaitForSeconds(0.35f);

        nextAttackTime = Time.time + attackCooldown;
        isBusy = false;
    }

    IEnumerator BlockStance()
    {
        isBusy = true;
        isBlocking = true;

        StopMoving();
        FacePlayer();

        anim.SetBool("isBlocking", true);

        yield return new WaitForSeconds(blockDuration);

        anim.SetBool("isBlocking", false);

        isBlocking = false;
        nextAttackTime = Time.time + 0.6f;
        isBusy = false;
    }

    public void ApplyKnockback(Vector2 knockbackVelocity, float duration)
    {
        StartCoroutine(KnockbackRoutine(knockbackVelocity, duration));
    }

    IEnumerator KnockbackRoutine(
        Vector2 knockbackVelocity,
        float duration
    )
    {
        isKnockedBack = true;
        anim.SetBool("isWalking", false);
        rb.velocity = knockbackVelocity;

        yield return new WaitForSeconds(duration);

        isKnockedBack = false;
    }

    public void TakeDamage(int damageAmount)
    {
        if (isBlocking && player != null)
        {
            bool attackFromFront =
                (isFacingRight && player.position.x > transform.position.x) ||
                (!isFacingRight && player.position.x < transform.position.x);

            if (attackFromFront)
            {
                Debug.Log("Crystal Guard blocked the frontal attack!");
                return;
            }
        }

        currentHealth -= damageAmount;
        StartCoroutine(HitFlash());

        if (currentHealth <= 0)
            Die();
    }

    IEnumerator HitFlash()
    {
        sr.color = new Color(1f, 0.45f, 0.45f, 1f);

        yield return new WaitForSeconds(0.12f);

        sr.color = Color.white;
    }

    void Die()
    {
        isBusy = true;
        StopMoving();

        Collider2D guardCollider = GetComponent<Collider2D>();

        if (guardCollider != null)
            guardCollider.enabled = false;

        Destroy(gameObject, 0.4f);
    }

    void Flip(bool goRight)
    {
        if (goRight && !isFacingRight)
        {
            isFacingRight = true;
            sr.flipX = false;

            if (attackPoint != null)
            {
                attackPoint.localPosition = new Vector3(
                    Mathf.Abs(attackPoint.localPosition.x),
                    attackPoint.localPosition.y,
                    0f
                );
            }
        }
        else if (!goRight && isFacingRight)
        {
            isFacingRight = false;
            sr.flipX = true;

            if (attackPoint != null)
            {
                attackPoint.localPosition = new Vector3(
                    -Mathf.Abs(attackPoint.localPosition.x),
                    attackPoint.localPosition.y,
                    0f
                );
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

        Vector2 hitOrigin = attackPoint != null
            ? (Vector2)attackPoint.position
            : (Vector2)transform.position +
              new Vector2(isFacingRight ? 1.2f : -1.2f, -0.2f);

        Gizmos.DrawWireSphere(hitOrigin, attackRadius);
    }
}