using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 3;
    public int currentHealth;
    public float invincibilityTime = 1.0f;

    [Header("Health Bar UI (Assign Whichever Your Prefab Uses)")]
    public Slider healthSlider;
    public Image healthFillImage;

    [HideInInspector] public bool hasShield = false;

    private bool isInvincible = false;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        ResetHealth();
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible || hasShield) return;

        currentHealth -= damage;
        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvincibilityFlash());
        }
    }

    void UpdateHealthUI()
    {
        int clampedHealth = Mathf.Max(currentHealth, 0);

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = clampedHealth;
        }

        if (healthFillImage != null)
        {
            healthFillImage.fillAmount = (float)clampedHealth / maxHealth;
        }
    }

    void Die()
    {
        hasShield = false;
        if (sr != null) sr.color = Color.white;
        ResetHealth();

        if (ZoneProgressionManager.Instance != null)
        {
            ZoneProgressionManager.Instance.RespawnPlayerInCurrentZone();
        }
    }

    IEnumerator InvincibilityFlash()
    {
        isInvincible = true;
        for (int i = 0; i < 5; i++)
        {
            if (sr != null) sr.color = new Color(1f, 0.4f, 0.4f, 0.6f);
            yield return new WaitForSeconds(invincibilityTime / 10f);
            if (sr != null) sr.color = Color.white;
            yield return new WaitForSeconds(invincibilityTime / 10f);
        }
        isInvincible = false;
    }
}