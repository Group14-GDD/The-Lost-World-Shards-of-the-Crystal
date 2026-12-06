using UnityEngine;

public class AskarRockTrigger : MonoBehaviour
{
    public AskarFallingRock[] targetRocks;
    private AskarFallingRock parentRock;

    void Awake()
    {
        parentRock = GetComponentInParent<AskarFallingRock>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (targetRocks != null && targetRocks.Length > 0)
        {
            foreach (AskarFallingRock rock in targetRocks)
            {
                if (rock != null)
                    rock.StartFall();
            }
        }
        else if (parentRock != null)
        {
            parentRock.StartFall();
        }
    }
}