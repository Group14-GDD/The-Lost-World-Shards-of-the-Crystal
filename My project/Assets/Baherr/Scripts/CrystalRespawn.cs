using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrystalRespawn : MonoBehaviour
{
    public GameObject guardPrefab;
    public Transform guardSpawnPoint;
    public GameObject crystalBlock;

    private bool triggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered || !other.CompareTag("Player"))
            return;

        triggered = true;

        Instantiate(
            guardPrefab,
            guardSpawnPoint.position,
            guardSpawnPoint.rotation
        );

        crystalBlock.SetActive(true);
        gameObject.SetActive(false);
    }
}
