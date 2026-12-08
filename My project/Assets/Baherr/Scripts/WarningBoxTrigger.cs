using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarningBoxTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<HunterStats>() == null)
            return;

        GetComponent<Collider2D>().enabled = false;

        FallingIcicleHazard[] icicles = FindObjectsOfType<FallingIcicleHazard>();
        
        foreach (FallingIcicleHazard icicle in icicles)
            icicle.StartFalling();
    }
}
