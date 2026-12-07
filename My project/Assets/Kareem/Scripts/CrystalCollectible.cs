using UnityEngine;

public class CrystalCollectible : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") ||
            other.transform.root.CompareTag("Player"))
        {
            Debug.Log("Crystal collected!");
            Destroy(gameObject);
        }
    }
}