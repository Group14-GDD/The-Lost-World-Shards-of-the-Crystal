using UnityEngine;

public class IvyClimb : MonoBehaviour
{
    [Header("Climb Settings")]
    public float climbSpeed = 4.5f;
    public float jumpOffForce = 7.5f;
    public bool autoGrabOnMove = true;

    [Header("Optional Prompt UI")]
    public GameObject climbHintUI;

    private Rigidbody2D playerRb;
    private Animator playerAnim;
    private float originalGravity;
    private bool playerInZone = false;
    private bool isClimbing = false;

    void Start()
    {
        if (climbHintUI != null) climbHintUI.SetActive(false);
    }

    void Update()
    {
        if (!playerInZone || playerRb == null) return;

        float vertical = Input.GetAxisRaw("Vertical"); // W/S or Up/Down arrows

        // Automatically latch onto the vine when pressing Up or Down
        if (!isClimbing && autoGrabOnMove && Mathf.Abs(vertical) > 0.1f)
        {
            StartClimbing();
        }

        if (isClimbing)
        {
            // Press Space to jump off the vine onto the ledge
            if (Input.GetButtonDown("Jump"))
            {
                StopClimbing();
                playerRb.velocity = new Vector2(playerRb.velocity.x, jumpOffForce);
                return;
            }

            // Climb up/down cleanly; freeze vertical fall when keys are released
            playerRb.velocity = new Vector2(playerRb.velocity.x * 0.5f, vertical * climbSpeed);

            SetClimbingAnim(true);
        }
    }

    void StartClimbing()
    {
        isClimbing = true;
        playerRb.gravityScale = 0f;
        playerRb.velocity = Vector2.zero;
    }

    void StopClimbing()
    {
        if (!isClimbing) return;
        isClimbing = false;

        if (playerRb != null)
        {
            playerRb.gravityScale = originalGravity;
        }

        SetClimbingAnim(false);
    }

    void SetClimbingAnim(bool state)
    {
        if (playerAnim == null) return;

        foreach (AnimatorControllerParameter param in playerAnim.parameters)
        {
            if (param.name == "isClimbing" && param.type == AnimatorControllerParameterType.Bool)
            {
                playerAnim.SetBool("isClimbing", state);
                break;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerRb = other.GetComponent<Rigidbody2D>();
            playerAnim = other.GetComponent<Animator>();

            if (playerRb != null)
            {
                originalGravity = playerRb.gravityScale;
                playerInZone = true;
                if (climbHintUI != null) climbHintUI.SetActive(true);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StopClimbing();
            playerInZone = false;
            playerRb = null;
            playerAnim = null;
            if (climbHintUI != null) climbHintUI.SetActive(false);
        }
    }
}