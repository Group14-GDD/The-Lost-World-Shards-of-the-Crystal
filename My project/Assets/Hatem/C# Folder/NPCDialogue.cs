using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class DialogueTurn
{
    public string speakerName;
    public Color nameColor = new Color(0.235f, 0.91f, 1f, 1f); // Default Cyan (#3CE8FF)
    [TextArea(2, 4)]
    public string sentence;
}

public class NPCDialogue : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public Text speakerText;
    public Text dialogueText;
    public Button nextButton;
    public Text nextButtonText;

    [Header("Typewriter & Controls")]
    public float typingSpeed = 0.025f;
    public KeyCode shortcutKey = KeyCode.E;

    [Header("Conversation (Hunter & Haven Guide)")]
    public DialogueTurn[] conversation = new DialogueTurn[]
    {
        new DialogueTurn {
            speakerName = "Hunter",
            nameColor = new Color(1f, 0.82f, 0.36f, 1f), // Warm Gold (#FFD15C)
            sentence = "Whew... those floor spikes and that Crystal Guard nearly had me. Who are you, and what is this place?"
        },
        new DialogueTurn {
            speakerName = "Haven Guide",
            nameColor = new Color(0.235f, 0.91f, 1f, 1f), // Rune Cyan (#3CE8FF)
            sentence = "Easy there, traveler. You've reached the Safe Haven—the ruins' ancient magic keeps the monsters out of this sanctuary."
        },
        new DialogueTurn {
            speakerName = "Hunter",
            nameColor = new Color(1f, 0.82f, 0.36f, 1f),
            sentence = "I'm searching for the second Crystal Shard to restore the Lost World. Do you know if it's still intact?"
        },
        new DialogueTurn {
            speakerName = "Haven Guide",
            nameColor = new Color(0.235f, 0.91f, 1f, 1f),
            sentence = "It is! My expedition left our supply pack right beside me before heading up to the Shrine Pyramid."
        },
        new DialogueTurn {
            speakerName = "Hunter",
            nameColor = new Color(1f, 0.82f, 0.36f, 1f),
            sentence = "Then that's where I'm headed next. Any advice before I make the climb?"
        },
        new DialogueTurn {
            speakerName = "Haven Guide",
            nameColor = new Color(0.235f, 0.91f, 1f, 1f),
            sentence = "Touch the Rune Pillar behind me to anchor your spirit first, then climb the eastern ivy wall—and watch your step on the shifting platforms!"
        }
    };

    private Transform player;
    private SpriteRenderer sr;
    private Animator anim;
    private bool playerInRange = false;
    private bool isTalking = false;
    private bool isTyping = false;
    private int currentIndex = 0;
    private Coroutine typingCoroutine;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        if (dialoguePanel != null) dialoguePanel.SetActive(false);

        if (nextButton != null)
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(OnNextButtonClicked);
        }
    }

    void Update()
    {
        if (playerInRange && player != null && sr != null)
        {
            sr.flipX = player.position.x < transform.position.x;
        }

        if (isTalking && Input.GetKeyDown(shortcutKey))
        {
            OnNextButtonClicked();
        }
    }

    public void StartDialogue()
    {
        if (conversation == null || conversation.Length == 0) return;

        isTalking = true;
        currentIndex = 0;

        if (dialoguePanel != null) dialoguePanel.SetActive(true);
        if (anim != null) anim.SetBool("isTalking", true);

        ShowCurrentTurn();
    }

    public void OnNextButtonClicked()
    {
        if (!isTalking) return;

        // First click finishes typing immediately; next click advances to the next sentence
        if (isTyping)
        {
            if (typingCoroutine != null) StopCoroutine(typingCoroutine);
            if (dialogueText != null) dialogueText.text = conversation[currentIndex].sentence;
            isTyping = false;
            UpdateButtonLabel();
            return;
        }

        currentIndex++;

        if (currentIndex < conversation.Length)
        {
            ShowCurrentTurn();
        }
        else
        {
            EndDialogue();
        }
    }

    void ShowCurrentTurn()
    {
        DialogueTurn turn = conversation[currentIndex];

        if (speakerText != null)
        {
            speakerText.text = turn.speakerName;
            speakerText.color = turn.nameColor;
        }

        UpdateButtonLabel();

        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(TypeLine(turn.sentence));
    }

    IEnumerator TypeLine(string line)
    {
        isTyping = true;
        if (dialogueText != null) dialogueText.text = "";

        foreach (char c in line)
        {
            if (dialogueText != null) dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        UpdateButtonLabel();
    }

    void UpdateButtonLabel()
    {
        if (nextButtonText == null) return;

        if (currentIndex >= conversation.Length - 1)
            nextButtonText.text = "Finish";
        else
            nextButtonText.text = "Next >>";
    }

    public void EndDialogue()
    {
        isTalking = false;
        isTyping = false;
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (anim != null) anim.SetBool("isTalking", false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.transform;
            playerInRange = true;
            if (!isTalking) StartDialogue();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (isTalking) EndDialogue();
        }
    }
}