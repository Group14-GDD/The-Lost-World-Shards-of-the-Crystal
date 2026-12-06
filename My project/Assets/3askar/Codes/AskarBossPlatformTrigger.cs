using UnityEngine;

public class AskarBossPlatformTrigger : MonoBehaviour
{
    public FinalBossController bossController;
    private bool activated = false;

    void Awake()
    {
        if (bossController != null)
            bossController.enabled = false;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!activated && collision.gameObject.CompareTag("Player"))
        {
            activated = true;
            if (bossController != null)
                bossController.enabled = true;
        }
    }
}