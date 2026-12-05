using System.Collections;
using UnityEngine;

public sealed class SkyStrongholdManager : MonoBehaviour
{
    public static SkyStrongholdManager Instance { get; private set; }
    public static bool GameOver { get { return Instance != null && Instance.lives <= 0; } }
    public HunterController player;
    public int startingHealth = 3;
    public int startingLives = 3;

    private int health;
    private int lives;
    private int crystals;
    private Vector3 checkpoint;
    private float invulnerableUntil;
    private float messageUntil;
    private string message = "";
    private bool completed;
    private bool respawning;
    private GUIStyle labelStyle;
    private GUIStyle titleStyle;

    private void Awake()
    {
        Instance = this;
        health = startingHealth;
        lives = startingLives;
        if (player == null) player = FindObjectOfType<HunterController>();
        if (player != null) checkpoint = player.transform.position;
    }

    private void OnDestroy() { if (Instance == this) Instance = null; }

    public void AddCrystal()
    {
        crystals++;
        ShowMessage("CRYSTAL SHARD +1");
    }

    public void ActivateCheckpoint(Vector3 position)
    {
        checkpoint = position;
        ShowMessage("CHECKPOINT ACTIVATED");
    }

    public void Damage(Vector3 source)
    {
        if (player == null || completed || respawning || Time.time < invulnerableUntil) return;
        health--;
        invulnerableUntil = Time.time + 1.25f;
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        if (body != null) body.velocity = new Vector2(Mathf.Sign(player.transform.position.x - source.x) * 3.2f, 5f);
        if (health <= 0)
        {
            lives--;
            if (lives <= 0)
            {
                ShowMessage("THE STRONGHOLD CLAIMS YOU - R TO RETRY");
                return;
            }
            health = startingHealth;
            StartCoroutine(Respawn());
        }
        else ShowMessage("HIT! WATCH YOUR STEP");
    }

    private IEnumerator Respawn()
    {
        respawning = true;
        yield return new WaitForSeconds(0.45f);
        if (player != null)
        {
            player.transform.position = checkpoint;
            Rigidbody2D body = player.GetComponent<Rigidbody2D>();
            if (body != null) body.velocity = Vector2.zero;
        }
        invulnerableUntil = Time.time + 1.5f;
        respawning = false;
        ShowMessage("RESPAWNED AT CHECKPOINT");
    }

    public void CompleteLevel()
    {
        if (completed) return;
        completed = true;
        ShowMessage("THE SKY SHARD IS YOURS - LEVEL COMPLETE");
    }

    private void ShowMessage(string text) { message = text; messageUntil = Time.time + 2.6f; }

    private void Update()
    {
        if (lives <= 0 && Input.GetKeyDown(KeyCode.R)) UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        if (player != null && Time.time < invulnerableUntil)
        {
            SpriteRenderer sr = player.GetComponent<SpriteRenderer>();
            if (sr != null) sr.enabled = Mathf.FloorToInt(Time.time * 14f) % 2 == 0;
        }
        else if (player != null)
        {
            SpriteRenderer sr = player.GetComponent<SpriteRenderer>();
            if (sr != null) sr.enabled = true;
        }
    }

private void OnGUI()
    {
        if (labelStyle == null)
        {
            labelStyle = new GUIStyle(GUI.skin.label);
            labelStyle.fontSize = 20;
            labelStyle.fontStyle = FontStyle.Bold;
            labelStyle.normal.textColor = new Color(0.82f, 0.98f, 1f);
            titleStyle = new GUIStyle(labelStyle);
            titleStyle.fontSize = 27;
            titleStyle.alignment = TextAnchor.MiddleCenter;
            titleStyle.wordWrap = true;
        }
        GUI.color = new Color(0.035f, 0.07f, 0.16f, 0.88f);
        GUI.Box(new Rect(18, 18, 390, 58), GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(new Rect(34, 27, 370, 38), "HP " + health + "   LIVES " + lives + "   SHARDS " + crystals, labelStyle);
        GUI.Label(new Rect(20, Screen.height - 42, 500, 28), "A / D or arrows: move     SPACE / W: jump", labelStyle);
        if (Time.time < messageUntil || completed || lives <= 0)
        {
            GUI.color = new Color(0.02f, 0.05f, 0.14f, 0.92f);
            GUI.Box(new Rect(Screen.width * 0.18f, Screen.height * 0.1f, Screen.width * 0.64f, 62), GUIContent.none);
            GUI.color = Color.white;
            GUI.Label(new Rect(Screen.width * 0.2f, Screen.height * 0.105f, Screen.width * 0.6f, 52), message, titleStyle);
        }
    }
}

public sealed class SkyCrystalPickup : MonoBehaviour
{
    public float bobHeight = 0.12f;
    public float bobSpeed = 2f;
    private Vector3 startPosition;
    private void Start() { startPosition = transform.position; }
    private void Update()
    {
        transform.position = startPosition + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.Rotate(0f, 0f, 26f * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<HunterController>() == null) return;
        if (SkyStrongholdManager.Instance != null) SkyStrongholdManager.Instance.AddCrystal();
        Destroy(gameObject);
    }
}

public sealed class SkyPatrolEnemy : MonoBehaviour
{
    public float patrolDistance = 1.6f;
    public float patrolSpeed = 1.1f;
    private Vector3 startPosition;
    private SpriteRenderer spriteRenderer;
private void Start() { startPosition = transform.position; spriteRenderer = GetComponentInChildren<SpriteRenderer>(); }
    private void Update()
    {
        float phase = Mathf.PingPong(Time.time * patrolSpeed, patrolDistance * 2f) - patrolDistance;
        transform.position = startPosition + Vector3.right * phase;
        if (spriteRenderer != null) spriteRenderer.flipX = Mathf.Cos(Time.time * patrolSpeed) < 0f;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<HunterController>() != null && SkyStrongholdManager.Instance != null)
            SkyStrongholdManager.Instance.Damage(transform.position);
    }
}

public sealed class SkyHazard : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<HunterController>() != null && SkyStrongholdManager.Instance != null)
            SkyStrongholdManager.Instance.Damage(transform.position);
    }
}

public sealed class SkyFallingRock : MonoBehaviour
{
    private Rigidbody2D body;
    private Vector3 startPosition;
    private bool released;
    private void Awake() { body = GetComponent<Rigidbody2D>(); startPosition = transform.position; }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<HunterController>() == null || released) return;
        released = true;
        body.gravityScale = 2.8f;
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.GetComponent<HunterController>() != null && SkyStrongholdManager.Instance != null)
            SkyStrongholdManager.Instance.Damage(transform.position);
    }
    private void Update()
    {
        if (transform.position.y < -10f)
        {
            transform.position = startPosition;
            body.velocity = Vector2.zero;
            body.gravityScale = 0f;
            released = false;
        }
    }
}

public sealed class SkyCheckpoint : MonoBehaviour
{
    public SpriteRenderer beacon;
    private bool activeCheckpoint;
    private void Update()
    {
        if (beacon != null)
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 3f);
            beacon.color = activeCheckpoint ? Color.Lerp(Color.white, new Color(0.35f, 1f, 1f), pulse) : Color.Lerp(Color.white, new Color(0.45f, 0.65f, 0.9f), pulse * 0.35f);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<HunterController>() == null || activeCheckpoint) return;
        activeCheckpoint = true;
        if (SkyStrongholdManager.Instance != null) SkyStrongholdManager.Instance.ActivateCheckpoint(transform.position + Vector3.up * 1.1f);
    }
}

public sealed class SkyLevelExit : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<HunterController>() != null && SkyStrongholdManager.Instance != null)
            SkyStrongholdManager.Instance.CompleteLevel();
    }
}

public sealed class SkyMovingPlatform : MonoBehaviour
{
    public float distance = 2.5f;
    public float speed = 0.7f;
    private Rigidbody2D body;
    private Vector2 origin;
    private void Awake() { body = GetComponent<Rigidbody2D>(); origin = transform.position; }
    private void FixedUpdate()
    {
        if (body != null) body.MovePosition(origin + Vector2.right * Mathf.Sin(Time.time * speed) * distance);
    }
}

public sealed class SkyCameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector2 minBounds;
    public Vector2 maxBounds = new Vector2(128f, 7f);
    public Vector2 offset = new Vector2(0f, 2.2f);
    public float smoothTime = 0.2f;
    private Vector3 velocity;
    private Camera cameraComponent;
    private void Awake() { cameraComponent = GetComponent<Camera>(); }
    private void LateUpdate()
    {
        if (target == null) return;
        float halfHeight = cameraComponent.orthographicSize;
        float halfWidth = halfHeight * cameraComponent.aspect;
        Vector3 desired = target.position + new Vector3(offset.x, offset.y, 0f);
        desired.x = Mathf.Clamp(desired.x, minBounds.x + halfWidth, maxBounds.x - halfWidth);
        desired.y = Mathf.Clamp(desired.y, minBounds.y + halfHeight, maxBounds.y - halfHeight);
        desired.z = -10f;
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
    }
}

public sealed class SkyParallax : MonoBehaviour
{
    public Transform cameraTransform;
    public float parallaxFactor = 0.15f;
    private Vector3 origin;
    private void Start() { origin = transform.position; }
    private void LateUpdate()
    {
        if (cameraTransform != null) transform.position = origin + new Vector3(cameraTransform.position.x * parallaxFactor, cameraTransform.position.y * parallaxFactor, 0f);
    }
}

public sealed class SkyCrystalPulse : MonoBehaviour
{
    public float speed = 2f;
    public float amount = 0.08f;
    private Vector3 startScale;
    private SpriteRenderer spriteRenderer;
    private void Start() { startScale = transform.localScale; spriteRenderer = GetComponent<SpriteRenderer>(); }
    private void Update()
    {
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * speed);
        transform.localScale = startScale * (1f + pulse * amount);
        if (spriteRenderer != null) spriteRenderer.color = Color.Lerp(Color.white, new Color(0.65f, 1f, 1f), pulse * 0.25f);
    }
}
