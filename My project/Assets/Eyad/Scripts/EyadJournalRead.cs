using UnityEngine;

public class EyadJournalRead : MonoBehaviour
{
    public GameObject journalPopup;
    public GameObject readPrompt;
    private bool isPlayerNear = false;

    private void Update()
    {
        if (!isPlayerNear || !Input.GetKeyDown(KeyCode.E)) return;

        if (journalPopup != null)
        {
            bool isOpen = !journalPopup.activeSelf;
            journalPopup.SetActive(isOpen);

            if (readPrompt != null)
            {
                readPrompt.SetActive(!isOpen);
            }
        }
    }

    private bool IsHunter(Collider2D other)
    {
        return other.CompareTag("Player") || other.transform.root.CompareTag("Player");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsHunter(other)) return;

        isPlayerNear = true;
        if (readPrompt != null && (journalPopup == null || !journalPopup.activeSelf))
        {
            readPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!IsHunter(other)) return;

        isPlayerNear = false;
        if (readPrompt != null) readPrompt.SetActive(false);
        if (journalPopup != null) journalPopup.SetActive(false);
    }
}