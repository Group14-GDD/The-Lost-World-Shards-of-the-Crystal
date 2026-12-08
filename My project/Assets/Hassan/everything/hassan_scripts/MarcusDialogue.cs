
using UnityEngine;
using TMPro;

public class MarcusDialogue : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;
    public TMP_Text continueArrow;

    public string[] dialogueLines =
    {
        "The camp was destroyed...",
        "Something terrible happened here.",
        "You must continue through the ruins and find out what happened."
    };

    private bool playerNearby;
    private bool dialogueOpen;
    private int currentLine;

    private Rigidbody2D playerRb;
    private RigidbodyConstraints2D originalConstraints;

    void Start()
    {
        dialoguePanel.SetActive(false);
    }

    void Update()
    {
        if (!playerNearby)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!dialogueOpen)
            {
                StartDialogue();
            }
            else
            {
                NextLine();
            }
        }

        if (dialogueOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseDialogue();
        }
    }

    void StartDialogue()
    {
        dialogueOpen = true;
        currentLine = 0;

        dialoguePanel.SetActive(true);
        dialogueText.text = dialogueLines[currentLine];

        playerRb = GameObject.FindGameObjectWithTag("Player")
            .GetComponent<Rigidbody2D>();

        if (playerRb != null)
        {
            originalConstraints = playerRb.constraints;
            playerRb.velocity = Vector2.zero;
            playerRb.constraints = RigidbodyConstraints2D.FreezeAll;
        }
    }

    void NextLine()
    {
        currentLine++;

        if (currentLine < dialogueLines.Length)
        {
            dialogueText.text = dialogueLines[currentLine];
        }
        else
        {
            CloseDialogue();
        }
    }

    void CloseDialogue()
    {
        dialogueOpen = false;
        dialoguePanel.SetActive(false);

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

            if (dialogueOpen)
            {
                CloseDialogue();
            }
        }
    }
}
