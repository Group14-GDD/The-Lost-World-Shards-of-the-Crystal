using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelPortal : MonoBehaviour
{
    
    private bool isLoading = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isLoading) return;

        if (other.CompareTag("Player"))
        {
            isLoading = true;
            SceneManager.LoadScene(2);
        }
    }
}