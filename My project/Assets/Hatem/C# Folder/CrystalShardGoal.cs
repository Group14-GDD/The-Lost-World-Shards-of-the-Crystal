using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CrystalShardGoal : MonoBehaviour
{
    [Header("Boss Lock")]
    [Tooltip("Drag the Crystal Guard enemy here. The shard stays hidden until this enemy dies.")]
    public GameObject bossGuard;

    [Header("Floating Animation")]
    public float floatAmplitude = 0.2f;
    public float floatSpeed = 2.5f;

    [Header("Victory UI")]
    public GameObject levelCompletePanel;
    public Button restartButton;

    [Header("Optional FX")]
    public ParticleSystem appearOrCollectFX;

    private Vector3 startPos;
    private SpriteRenderer sr;
    private Collider2D col;
    private bool isUnlocked = false;
    private bool collected = false;

    void Start()
    {
        startPos = transform.position;
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartLevel);
        }

        // If a boss guard is assigned and alive, hide the crystal at the start
        if (IsGuardAlive())
        {
            SetShardVisible(false);
        }
        else
        {
            isUnlocked = true;
            SetShardVisible(true);
        }
    }

    void Update()
    {
        if (collected) return;

        // Check if the Crystal Guard has just been defeated
        if (!isUnlocked && !IsGuardAlive())
        {
            isUnlocked = true;
            SetShardVisible(true);

            if (appearOrCollectFX != null)
            {
                appearOrCollectFX.transform.position = transform.position;
                appearOrCollectFX.Play();
            }
        }

        if (!isUnlocked) return;

        // Smooth hover animation once the crystal appears
        float newY = startPos.y + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }

    bool IsGuardAlive()
    {
        return bossGuard != null && bossGuard.activeInHierarchy;
    }

    void SetShardVisible(bool visible)
    {
        if (sr != null) sr.enabled = visible;
        if (col != null) col.enabled = visible;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isUnlocked || collected || !other.CompareTag("Player")) return;

        collected = true;
        SetShardVisible(false);

        if (appearOrCollectFX != null)
        {
            appearOrCollectFX.transform.position = transform.position;
            appearOrCollectFX.Play();
        }

        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        if (rb != null) rb.velocity = Vector2.zero;

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}