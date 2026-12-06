using UnityEngine;

public class BulletDamage : MonoBehaviour
{
    public int damage = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            ShardHopperHealth hopper = other.GetComponent<ShardHopperHealth>();
            if (hopper != null)
            {
                hopper.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }
}