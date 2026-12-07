using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class EyadHunterStats : MonoBehaviour
{
    public int maxHealth = 3;
    public int health = 3;
    public static int lives = 3;
    public static int score = 0;
    public static bool hasHeart = false;

    public Image healthBar;
    public TextMeshProUGUI scoreUI;
    public TextMeshProUGUI livesUI;

    private float flickerTime = 0f;
    public float flickerDuration = 0.1f;

    private SpriteRenderer sr;

    public bool isImmune = false;
    private float immunityTime = 0f;
    public float immunityDuration = 1.5f;

    private Transform activeCheckpoint;
    private Vector3 startPosition;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        startPosition = transform.position;
        health = maxHealth;

        if (lives <= 0)
            lives = 3;

        // Match Level 5 checkpoint names with safe fallbacks
        GameObject firstFlag = GameObject.Find("FlagCheckpoint");
        if (firstFlag == null) firstFlag = GameObject.Find("CheckPoint");
        if (firstFlag == null) firstFlag = GameObject.Find("SpikeRespawnPoint");

        if (firstFlag != null)
            activeCheckpoint = firstFlag.transform;

        if (healthBar != null)
            healthBar.fillAmount = (float)health / maxHealth;
    }

    void Update()
    {
        if (isImmune)
        {
            SpriteFlicker();
            immunityTime += Time.deltaTime;
            if (immunityTime >= immunityDuration)
            {
                isImmune = false;
                flickerTime = 0f;
                if (sr != null)
                    sr.enabled = true;
            }
        }

        if (scoreUI != null)
            scoreUI.text = " " + score;

        if (livesUI != null)
            livesUI.text = " " + lives;
    }

    public void TakeDamage(float damage)
    {
        TakeDamage(Mathf.RoundToInt(damage));
    }

    public void TakeDamage(int damage)
    {
        if (isImmune || damage <= 0) return;

        health -= damage;
        if (health < 0)
            health = 0;

        if (healthBar != null)
            healthBar.fillAmount = (float)health / maxHealth;

        if (lives > 0 && health == 0)
        {
            Vector3 posBeforeRespawn = transform.position;
            LevelManager levelManager = FindObjectOfType<LevelManager>();
            if (levelManager != null)
                levelManager.RespawnPlayer();

            if (Vector3.Distance(transform.position, posBeforeRespawn) < 0.01f)
            {
                transform.position = activeCheckpoint != null ? activeCheckpoint.position : startPosition;
            }

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.velocity = Vector2.zero;

            health = maxHealth;
            if (healthBar != null)
                healthBar.fillAmount = 1f;

            lives--;
            isImmune = true;
            immunityTime = 0f;
            flickerTime = 0f;
            if (sr != null)
                sr.enabled = true;
        }
        else if (lives <= 0 && health == 0)
        {
            if (SceneManager.sceneCountInBuildSettings > 3)
                SceneManager.LoadScene(3);
            else
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        else
        {
            isImmune = true;
            immunityTime = 0f;
            flickerTime = 0f;
        }
    }

    void SpriteFlicker()
    {
        if (flickerTime < flickerDuration)
        {
            flickerTime += Time.deltaTime;
        }
        else
        {
            if (sr != null)
                sr.enabled = !sr.enabled;
            flickerTime = 0f;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        string objName = other.gameObject.name.ToLower();
        if (other.CompareTag("Checkpoint") || objName.Contains("checkpoint") || objName.Contains("flag"))
        {
            activeCheckpoint = other.transform;
        }
    }
}