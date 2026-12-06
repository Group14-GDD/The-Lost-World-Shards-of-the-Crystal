using System.Collections;
using UnityEngine;

public class FinalBossController : EnemyController
{
    public Transform player;
    public Animator animator;
    public Rigidbody2D rb;
    public Transform shootingPoint;
    public GameObject bossProjectilePrefab;

    public float stopDistance = 1.5f;
    public float attackRange = 5f;
    public float attackCooldown = 2f;
    public float shotDelay = 0.25f;

    private float nextAttackTime;
    private bool shotPending;

    void Update()
    {
        float distanceX = player.position.x - transform.position.x;
        bool facingLeft = distanceX < 0f;

        sr.flipX = facingLeft;
        animator.SetBool("IsRunning", Mathf.Abs(distanceX) > stopDistance);

        if (Mathf.Abs(distanceX) <= attackRange &&
            Time.time >= nextAttackTime &&
            !shotPending)
        {
            animator.SetTrigger("Attack");
            shotPending = true;
            nextAttackTime = Time.time + attackCooldown;
            StartCoroutine(ShootAfterDelay());
        }
    }

    void FixedUpdate()
    {
        float distanceX = player.position.x - transform.position.x;

        if (Mathf.Abs(distanceX) > stopDistance)
        {
            rb.velocity = new Vector2(
                Mathf.Sign(distanceX) * maxSpeed,
                rb.velocity.y
            );
        }
        else
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }
    }

    IEnumerator ShootAfterDelay()
    {
        yield return new WaitForSeconds(shotDelay);

        float direction = player.position.x >= transform.position.x ? 1f : -1f;

        Vector3 localPoint = transform.InverseTransformPoint(shootingPoint.position);
        localPoint.x = Mathf.Abs(localPoint.x) * direction;

        Vector3 spawnPosition = transform.TransformPoint(localPoint);
        Quaternion rotation = Quaternion.Euler(
            0f,
            0f,
            direction < 0f ? 180f : 0f
        );

        Instantiate(bossProjectilePrefab, spawnPosition, rotation);
        shotPending = false;
    }
}