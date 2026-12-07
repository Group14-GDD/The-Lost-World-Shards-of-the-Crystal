using System.Collections;
using System.Reflection;
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum PowerUpType
    {
        SpeedBoost,
        JumpBoost,
        Shield
    }

    [Header("Select Power-Up Type")]
    public PowerUpType type = PowerUpType.SpeedBoost;

    [Header("Sprites (Assign Once on Prefab)")]
    public Sprite speedSprite;
    public Sprite jumpSprite;
    public Sprite shieldSprite;

    [Header("Effect Settings")]
    public float duration = 6f;
    public float speedMultiplier = 1.5f;
    public float jumpMultiplier = 1.35f;

    [Header("Idle Hover Animation")]
    public float bobSpeed = 2.5f;
    public float bobHeight = 0.12f;

    private Vector3 startPos;
    private bool collected = false;

    void OnValidate()
    {
        UpdateVisualSprite();
    }

    void Start()
    {
        startPos = transform.position;
        UpdateVisualSprite();
    }

    public void UpdateVisualSprite()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;

        switch (type)
        {
            case PowerUpType.SpeedBoost:
                if (speedSprite != null) sr.sprite = speedSprite;
                break;
            case PowerUpType.JumpBoost:
                if (jumpSprite != null) sr.sprite = jumpSprite;
                break;
            case PowerUpType.Shield:
                if (shieldSprite != null) sr.sprite = shieldSprite;
                break;
        }
    }

    void Update()
    {
        if (collected) return;
        float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player")) return;

        collected = true;

        // Hide visual & collider while buff timer runs
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        StartCoroutine(ApplyPowerUp(other.gameObject));
    }

    IEnumerator ApplyPowerUp(GameObject player)
    {
        SpriteRenderer playerSR = player.GetComponent<SpriteRenderer>();

        if (type == PowerUpType.Shield)
        {
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health != null) health.hasShield = true;
            if (playerSR != null) playerSR.color = new Color(1f, 0.9f, 0.35f, 1f); // Gold aura

            yield return new WaitForSeconds(duration);

            if (health != null) health.hasShield = false;
            if (playerSR != null) playerSR.color = Color.white;
        }
        else if (type == PowerUpType.SpeedBoost)
        {
            if (playerSR != null) playerSR.color = new Color(0.4f, 0.85f, 1f, 1f); // Blue aura
            yield return ModifyPlayerStat(player, new[] { "moveSpeed", "speed", "runSpeed" }, speedMultiplier);
            if (playerSR != null) playerSR.color = Color.white;
        }
        else if (type == PowerUpType.JumpBoost)
        {
            if (playerSR != null) playerSR.color = new Color(0.45f, 1f, 0.5f, 1f); // Green aura
            yield return ModifyPlayerStat(player, new[] { "jumpForce", "jumpHeight", "jumpPower" }, jumpMultiplier);
            if (playerSR != null) playerSR.color = Color.white;
        }

        Destroy(gameObject);
    }

    IEnumerator ModifyPlayerStat(GameObject player, string[] possibleFieldNames, float multiplier)
    {
        MonoBehaviour targetScript = null;
        FieldInfo targetField = null;
        float originalValue = 0f;

        foreach (MonoBehaviour mb in player.GetComponents<MonoBehaviour>())
        {
            if (mb == null) continue;
            foreach (string fieldName in possibleFieldNames)
            {
                FieldInfo f = mb.GetType().GetField(fieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (f != null && f.FieldType == typeof(float))
                {
                    targetScript = mb;
                    targetField = f;
                    originalValue = (float)f.GetValue(mb);
                    break;
                }
            }
            if (targetField != null) break;
        }

        if (targetField != null)
        {
            targetField.SetValue(targetScript, originalValue * multiplier);
            yield return new WaitForSeconds(duration);
            if (targetScript != null)
                targetField.SetValue(targetScript, originalValue);
        }
        else
        {
            yield return new WaitForSeconds(duration);
        }
    }
}