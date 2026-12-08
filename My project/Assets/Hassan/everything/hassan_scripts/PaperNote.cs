
using UnityEngine;
using TMPro;

public class PaperNote : MonoBehaviour
{
    public GameObject notePanel;
    public TMP_Text noteText;

    public string noteMessage =
        "We found something strange in the ruins. The Guardian Crystal has been shattered. Someone must discover what happened before the darkness spreads.";

    private bool playerNearby;
    private bool noteOpen;

    private Rigidbody2D playerRb;
    private RigidbodyConstraints2D originalConstraints;

    private SpriteRenderer paperRenderer;
    private Collider2D paperCollider;

    void Start()
    {
        paperRenderer = GetComponent<SpriteRenderer>();
        paperCollider = GetComponent<Collider2D>();

        notePanel.SetActive(false);
    }

    void Update()
    {
        if (!playerNearby && !noteOpen)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!noteOpen)
            {
                OpenNote();
            }
            else
            {
                CloseNote();
            }
        }

        if (noteOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseNote();
        }
    }

    void OpenNote()
    {
        noteOpen = true;

        paperRenderer.enabled = false;
        paperCollider.enabled = false;

        notePanel.SetActive(true);
        noteText.text = noteMessage;

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            playerRb = player.GetComponent<Rigidbody2D>();

            if (playerRb != null)
            {
                originalConstraints = playerRb.constraints;
                playerRb.velocity = Vector2.zero;
                playerRb.constraints = RigidbodyConstraints2D.FreezeAll;
            }
        }
    }

    void CloseNote()
    {
        noteOpen = false;
        notePanel.SetActive(false);

        if (playerRb != null)
        {
            playerRb.constraints = originalConstraints;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }
}
