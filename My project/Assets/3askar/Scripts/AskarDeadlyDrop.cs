using UnityEngine;

public class AskarDeadlyDrop : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            AskarLevelManager lm = FindObjectOfType<AskarLevelManager>();
            if (lm != null)
                lm.RespawnPlayer();
        }
    }
}