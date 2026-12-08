using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnterTheCorridor : MonoBehaviour
{
    // Start is called before the first frame update
    public SpriteRenderer spriteRenderer; 
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            spriteRenderer.enabled = false;
        }
    }
}
