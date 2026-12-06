using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathZone : MonoBehaviour
{
    public Transform respawnPoint; // Optional: leave empty to respawn at level start

    private Vector3 defaultSpawn;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            defaultSpawn = player.transform.position;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // If your team has a Health/Damage script on Hunter, you can call TakeDamage() here instead
        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.velocity = Vector2.zero;

        other.transform.position = (respawnPoint != null) ? respawnPoint.position : defaultSpawn;
    }
}