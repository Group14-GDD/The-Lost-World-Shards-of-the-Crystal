using System.Collections;
using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;
    public TextMeshProUGUI CharacterSpeaking;
    public Animator AndreaAnimator;

    private string[] dialogueSentences;
    private int index = 0;

    public float typingSpeed;
    public GameObject continueButton;
    public GameObject dialogueBox;
    public Rigidbody2D playerRB;

    void Start()
    {
        dialogueBox.SetActive(false);
        continueButton.SetActive(false);

        if (AndreaAnimator != null)
            AndreaAnimator.SetBool("IsSpeaking", false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            NextSentence();
        }
    }

    public IEnumerator TypeDialogue()
    {
        dialogueBox.SetActive(true);
        continueButton.SetActive(false);

        playerRB.constraints =
            RigidbodyConstraints2D.FreezePositionX |
            RigidbodyConstraints2D.FreezePositionY;

        
        string fullLine = dialogueSentences[index];
        int colonIndex = fullLine.IndexOf(':');

        string speaker = "";
        string sentence = fullLine;

        if (colonIndex >= 0)
        {
            speaker = fullLine.Substring(0, colonIndex).Trim();
            sentence = fullLine.Substring(colonIndex + 1).Trim();
        }

        CharacterSpeaking.text = speaker;
        textDisplay.text = "";

       
        if (AndreaAnimator != null)
        {
            AndreaAnimator.SetBool(
                "IsSpeaking",
                speaker == "Andrea"
            );
        }

        foreach (char letter in sentence)
        {
            textDisplay.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        continueButton.SetActive(true);
    }

    public void SetSentences(string[] sentences)
    {
        dialogueSentences = sentences;
    }

    public void NextSentence()
    {
        continueButton.SetActive(false);

        if (index < dialogueSentences.Length - 1)
        {
            index++;
            textDisplay.text = "";
            StartCoroutine(TypeDialogue());
        }
        else
        {
            textDisplay.text = "";
            CharacterSpeaking.text = "";
            dialogueBox.SetActive(false);
            dialogueSentences = null;
            index = 0;

            if (AndreaAnimator != null)
                AndreaAnimator.SetBool("IsSpeaking", false);

            playerRB.constraints = RigidbodyConstraints2D.None;
            playerRB.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }
}