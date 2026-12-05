using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D), typeof(SpriteRenderer))]
public sealed class HunterController : MonoBehaviour
{
    public float moveSpeed = 5.2f;
    public float jumpSpeed = 10.4f;
    public float coyoteTime = 0.14f;
    public float jumpBufferTime = 0.12f;
    public Sprite[] idleFrames;
    public Sprite[] runFrames;
    public Sprite jumpFrame;

    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;
    private float horizontalInput;
    private float lastGroundedAt = -100f;
    private float jumpPressedAt = -100f;
    private float nextAnimationAt;
    private int animationFrame;

    public bool IsGrounded { get { return Time.time - lastGroundedAt <= coyoteTime; } }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        body.gravityScale = 2.8f;
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    private void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) horizontalInput = -1f;
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) horizontalInput = 1f;
        if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) jumpPressedAt = Time.time;
        if (horizontalInput < -0.01f) spriteRenderer.flipX = true;
        else if (horizontalInput > 0.01f) spriteRenderer.flipX = false;

        if (Time.time >= nextAnimationAt)
        {
            nextAnimationAt = Time.time + 0.11f;
            animationFrame++;
        }
        if (Mathf.Abs(body.velocity.y) > 0.7f && jumpFrame != null)
        {
            spriteRenderer.sprite = jumpFrame;
        }
        else if (Mathf.Abs(body.velocity.x) > 0.1f && runFrames != null && runFrames.Length > 0)
        {
            spriteRenderer.sprite = runFrames[animationFrame % runFrames.Length];
        }
        else if (idleFrames != null && idleFrames.Length > 0)
        {
            spriteRenderer.sprite = idleFrames[animationFrame % idleFrames.Length];
        }
    }

    private void FixedUpdate()
    {
        if (SkyStrongholdManager.GameOver) return;
        body.velocity = new Vector2(horizontalInput * moveSpeed, body.velocity.y);
        bool jumpBuffered = Time.time - jumpPressedAt <= jumpBufferTime;
        bool canJump = Time.time - lastGroundedAt <= coyoteTime;
        if (jumpBuffered && canJump)
        {
            body.velocity = new Vector2(body.velocity.x, jumpSpeed);
            lastGroundedAt = -100f;
            jumpPressedAt = -100f;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) { RecordGroundContact(collision); }
    private void OnCollisionStay2D(Collision2D collision) { RecordGroundContact(collision); }

    private void RecordGroundContact(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.45f)
            {
                lastGroundedAt = Time.time;
                return;
            }
        }
    }
}
