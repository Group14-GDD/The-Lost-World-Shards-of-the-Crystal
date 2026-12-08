using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Adam252097LevelManager : MonoBehaviour
{
    public GameObject CurrentCheckpoint; 
    public Transform player;
	
    
	void Start () {

	CurrentCheckpoint = null;

	}
	

	void Update () {
	
	}

    public void RespawnPlayer()
    {
        FindObjectOfType<HunterController>().transform.position = CurrentCheckpoint.transform.position;
        
    }
}
