using System.Collections;
using UnityEngine;

public class ShardHopperAI : MonoBehaviour
{
    [Header("Patrol & Hopper Settings")]
    public float patrolRange = 4f;
    public float speed = 2.5f;
    public float jumpForce = 4.5f;
    public float timeBetweenHops = 1.5f;

    [Header("Targeting & Attack")]
    public float detectionRange = 7f;
    public float attackRange = 3.2f;
    public float attackCooldown = 2f;
    public int contactDamage = 1;

    private Transform player;
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;

    private Vector3 startPos;
    private bool isFacingRight = true;
    private bool isActionActive = false;
    private float nextActionTime = 0f;
    private int currentHealth = 2;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        startPos = transform.position;

        FindPlayer();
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
            if (player == null) return;
        }

        if (isActionActive || Time.time < nextActionTime) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange)
        {
            StartCoroutine(PerformAttack());
        }
        else if (distanceToPlayer <= detectionRange)
        {
            StartCoroutine(HopTowardPlayer());
        }
        else
        {
            StartCoroutine(PatrolHop());
        }
    }

    IEnumerator PatrolHop()
    {
        isActionActive = true;

        float targetX = startPos.x + Random.Range(-patrolRange, patrolRange);
        bool shouldGoRight = targetX > transform.position.x;
        Flip(shouldGoRight);

        anim.SetBool("isHopping", true);
        rb.velocity = new Vector2(shouldGoRight ? speed : -speed, jumpForce);

        yield return new WaitForSeconds(0.55f);
        anim.SetBool("isHopping", false);
        rb.velocity = new Vector2(0f, rb.velocity.y);

        nextActionTime = Time.time + timeBetweenHops;
        isActionActive = false;
    }

    IEnumerator HopTowardPlayer()
    {
        isActionActive = true;

        bool toPlayerRight = player.position.x > transform.position.x;
        Flip(toPlayerRight);

        anim.SetBool("isHopping", true);
        rb.velocity = new Vector2(toPlayerRight ? speed * 1.4f : -speed * 1.4f, jumpForce * 1.1f);

        yield return new WaitForSeconds(0.5f);
        anim.SetBool("isHopping", false);
        rb.velocity = new Vector2(0f, rb.velocity.y);

        nextActionTime = Time.time + (timeBetweenHops * 0.5f);
        isActionActive = false;
    }

    IEnumerator PerformAttack()
    {
        isActionActive = true;
        rb.velocity = new Vector2(0f, rb.velocity.y);

        bool playerIsRight = player.position.x > transform.position.x;
        Flip(playerIsRight);

        anim.SetTrigger("attack");
        yield return new WaitForSeconds(0.2f);

        float lungeDirection = playerIsRight ? 1f : -1f;
        rb.velocity = new Vector2(lungeDirection * (speed * 3f), 1.5f);

        yield return new WaitForSeconds(0.45f);
        rb.velocity = new Vector2(0f, rb.velocity.y);

        nextActionTime = Time.time + attackCooldown;
        isActionActive = false;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        DamagePlayer(collision.gameObject);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        DamagePlayer(collision.gameObject);
    }

    void DamagePlayer(GameObject target)
    {
        if (!target.CompareTag("Player")) return;

        PlayerHealth health = target.GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.TakeDamage(contactDamage);
        }
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        anim.SetTrigger("takeDamage");

        float knockbackDir = player != null && player.position.x > transform.position.x ? -1f : 1f;
        rb.velocity = new Vector2(knockbackDir * 3f, 3f);

        if (currentHealth <= 0)
            StartCoroutine(Die());
    }

    IEnumerator Die()
    {
        isActionActive = true;
        rb.velocity = Vector2.zero;
        GetComponent<Collider2D>().enabled = false;
        enabled = false;

        yield return new WaitForSeconds(1.2f);
        Destroy(gameObject);
    }

    private void Flip(bool goRight)
    {
        if (goRight && !isFacingRight)
        {
            isFacingRight = true;
            sr.flipX = false;
        }
        else if (!goRight && isFacingRight)
        {
            isFacingRight = false;
            sr.flipX = true;
        }
    }
}