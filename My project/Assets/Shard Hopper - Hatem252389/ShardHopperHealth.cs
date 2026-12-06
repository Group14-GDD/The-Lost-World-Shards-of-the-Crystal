using System.Collections;
using UnityEngine;

public class ShardHopperHealth : MonoBehaviour
{
    public int maxHealth = 3;

    private int currentHealth;
    private SpriteRenderer sr;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        sr = GetComponent<SpriteRenderer>();
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        StartCoroutine(HitFlash());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    IEnumerator HitFlash()
    {
        if (sr != null)
        {
            sr.color = new Color(1f, 0.4f, 0.4f, 1f);
            yield return new WaitForSeconds(0.1f);
            sr.color = Color.white;
        }
    }

    void Die()
    {
        isDead = true;
        GetComponent<Collider2D>().enabled = false;
        Destroy(gameObject, 0.2f);
    }
}