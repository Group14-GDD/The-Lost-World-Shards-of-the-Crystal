using UnityEngine;

public class HunterController : MonoBehaviour
{
    public float moveSpeed;
    public float jumpHeight;

    public KeyCode Spacebar;
    public KeyCode L;
    public KeyCode R;

    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask whatIsGround;

    private bool grounded;
    private Animator anim;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Jump
        if (Input.GetKeyDown(Spacebar) && grounded)
        {
            Jump();
        }

        // Face the direction Hunter is moving
        if (Input.GetKey(L))
        {
            if (spriteRenderer != null)
                spriteRenderer.flipX = true;
        }
        else if (Input.GetKey(R))
        {
            if (spriteRenderer != null)
                spriteRenderer.flipX = false;
        }

        // Update animation parameters
        if (anim != null)
        {
            anim.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
            anim.SetFloat("Height", rb.velocity.y);
            anim.SetBool("Grounded", grounded);
        }
    }

    void FixedUpdate()
    {
        grounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            whatIsGround
        );

        // Set horizontal speed every physics frame.
        // When neither key is pressed, moveInput is 0 and Hunter stops.
        float moveInput = 0f;

        if (Input.GetKey(L))
            moveInput = -1f;
        else if (Input.GetKey(R))
            moveInput = 1f;

        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
    }

    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpHeight);
    }
}