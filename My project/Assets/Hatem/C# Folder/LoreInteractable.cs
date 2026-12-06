using UnityEngine;
using UnityEngine.UI;

public class LoreInteractable : MonoBehaviour
{
    [Header("Lore UI")]
    public GameObject lorePanel;
    public Text titleText;
    public Text bodyText;
    public Button closeButton;

    [Header("Note Content")]
    public string noteTitle = "Expedition Field Note — Day 14";
    [TextArea(4, 8)]
    public string noteContent =
        "We made camp inside this rune-warded sanctuary after losing two scouts to the Crystal Guard.\n\n" +
        "The second Crystal Shard is sealed atop the Shrine Pyramid beyond the eastern ivy wall. " +
        "Watch the shifting stone platforms—they crumble moments after you step on them!";

    [Header("Visual Highlight")]
    public Color highlightTint = new Color(1f, 0.92f, 0.7f, 1f);

    private SpriteRenderer sr;
    private Color originalColor;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;

        if (lorePanel != null) lorePanel.SetActive(false);

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(CloseNote);
        }
    }

    public void OpenNote()
    {
        if (titleText != null) titleText.text = noteTitle;
        if (bodyText != null) bodyText.text = noteContent;
        if (lorePanel != null) lorePanel.SetActive(true);
    }

    public void CloseNote()
    {
        if (lorePanel != null) lorePanel.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (sr != null) sr.color = highlightTint;
            OpenNote();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (sr != null) sr.color = originalColor;
            CloseNote();
        }
    }
}