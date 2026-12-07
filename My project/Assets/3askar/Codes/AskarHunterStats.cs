using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class AskarHunterStats : MonoBehaviour
{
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

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        GameObject firstFlag = GameObject.Find("FlagCheckpoint");
        if (firstFlag != null)
            activeCheckpoint = firstFlag.transform;

        if (healthBar != null)
            healthBar.fillAmount = health / 3f;
    }

    void Update()
    {
        if (isImmune == true)
        {
            SpriteFlicker();
            immunityTime = immunityTime + Time.deltaTime;
            if (immunityTime >= immunityDuration)
            {
                isImmune = false;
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
        if (isImmune == false)
        {
            health = health - damage;
            if (health < 0)
                health = 0;

            if (healthBar != null)
                healthBar.fillAmount = this.health / 3f;

            if (lives > 0 && health == 0)
            {
                Vector3 posBeforeRespawn = transform.position;
                LevelManager levelManager = FindObjectOfType<LevelManager>();
                if (levelManager != null)
                    levelManager.RespawnPlayer();

                if (activeCheckpoint != null && Vector3.Distance(transform.position, posBeforeRespawn) < 0.01f)
                    transform.position = activeCheckpoint.position;

                Rigidbody2D rb = GetComponent<Rigidbody2D>();
                if (rb != null)
                    rb.velocity = Vector2.zero;

                health = 3;
                if (healthBar != null)
                    healthBar.fillAmount = this.health / 3f;

                lives--;
                isImmune = false;
                if (sr != null)
                    sr.enabled = true;
            }
            else if (lives == 0 && health == 0)
            {
                SceneManager.LoadScene(3);
            }
            else
            {
                isImmune = true;
                immunityTime = 0f;
            }
        }
    }

    void SpriteFlicker()
    {
        if (flickerTime < flickerDuration)
        {
            flickerTime = flickerTime + Time.deltaTime;
        }
        else if (flickerTime >= flickerDuration)
        {
            if (sr != null)
                sr.enabled = !(sr.enabled);
            flickerTime = 0;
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