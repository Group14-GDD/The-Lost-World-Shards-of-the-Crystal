using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool activated;

    public CheckpointPopupUI popupUI;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated || !other.CompareTag("Player"))
            return;

        RespawnManager manager = other.GetComponent<RespawnManager>();
        if (manager == null)
            return;

        manager.SetCheckpoint(transform);
        activated = true;

        if (popupUI != null)
            popupUI.ShowPopup();

        Debug.Log("Checkpoint activated!");
    }
}