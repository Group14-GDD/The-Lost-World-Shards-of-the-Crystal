
using UnityEngine;

public class CrystalPickup : MonoBehaviour
{
    public GameObject ancientGateway;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ancientGateway.SetActive(true);
            Destroy(gameObject);
        }
    }
}
