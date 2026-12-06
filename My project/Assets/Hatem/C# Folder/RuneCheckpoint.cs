using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class RuneCheckpoint : MonoBehaviour
{
    [Header("Checkpoint Visuals")]
    public Color inactiveColor = Color.white;
    public Color activeRuneColor = new Color(0.235f, 0.91f, 1f, 1f); // Rune Cyan (#3CE8FF)
    public float glowPulseSpeed = 2.5f;

    [Header("Checkpoint UI Popup")]
    public Text statusText;
    public string message = "Checkpoint Anchored";
    public float messageDuration = 2.2f;

    [Header("Respawn Offset")]
    public Vector3 respawnOffset = new Vector3(0f, 0.5f, 0f);

    private SpriteRenderer sr;
    private bool isActivated = false;

    public static Vector3? LatestCheckpointPosition { get; private set; }

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = inactiveColor;
        if (statusText != null) statusText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (isActivated && sr != null)
        {
            float pulse = (Mathf.Sin(Time.time * glowPulseSpeed) + 1f) * 0.5f;
            sr.color = Color.Lerp(Color.white, activeRuneColor, 0.45f + pulse * 0.55f);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActivated && other.CompareTag("Player"))
        {
            ActivateCheckpoint(other.gameObject);
        }
    }

    void ActivateCheckpoint(GameObject player)
    {
        isActivated = true;
        LatestCheckpointPosition = transform.position + respawnOffset;

        player.SendMessage("SetCheckpoint", LatestCheckpointPosition.Value, SendMessageOptions.DontRequireReceiver);

        if (statusText != null)
        {
            StartCoroutine(ShowCheckpointMessage());
        }
    }

    IEnumerator ShowCheckpointMessage()
    {
        statusText.text = message;
        statusText.color = activeRuneColor;
        statusText.gameObject.SetActive(true);
        yield return new WaitForSeconds(messageDuration);
        statusText.gameObject.SetActive(false);
    }
}