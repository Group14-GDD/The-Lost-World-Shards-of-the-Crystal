using UnityEngine;
using UnityEngine.SceneManagement;

public class EyadSpikeHazard : MonoBehaviour
{
    [Tooltip("Leave empty to reload the current level, or assign a respawn point.")]
    public Transform respawnPoint;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (respawnPoint != null)
            {
                other.transform.position = respawnPoint.position;
                Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
                if (rb != null) rb.velocity = Vector2.zero;
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }
}