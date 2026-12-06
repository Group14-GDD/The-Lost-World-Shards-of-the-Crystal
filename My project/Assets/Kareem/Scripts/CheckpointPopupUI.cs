using System.Collections;
using UnityEngine;

public class CheckpointPopupUI : MonoBehaviour
{
    [SerializeField] private GameObject popup;
    private Coroutine hideRoutine;

    public void ShowPopup()
    {
        if (popup == null)
        {
            Debug.LogError("CheckpointPopupUI: Popup is not assigned.");
            return;
        }

        popup.SetActive(true);

        if (hideRoutine != null)
            StopCoroutine(hideRoutine);

        hideRoutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSecondsRealtime(2f);

        popup.SetActive(false);
        hideRoutine = null;
    }
}