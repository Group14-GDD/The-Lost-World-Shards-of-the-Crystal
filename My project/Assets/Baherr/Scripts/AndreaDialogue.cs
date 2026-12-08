using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AndreaDialogue : MonoBehaviour
{
    public DialogueManager dialogueManager;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player") 
        {


            string[] dialogue = {
            "Hunter: Andrea! I was starting to think I'd lost you for good.",
            "Andrea: The storm separated me from the others. I made it to this shelter, but I couldn't safely search for you.",
            "Hunter: The climb nearly stopped me. The ice kept slipping, icicles fell around me, and the bridge almost gave way.",
            "Andrea: You made it across... I was afraid you wouldn't find this place.",
            "Hunter: I'm glad you're safe. Come with me-we should stay together.",
            "Andrea: I can't leave yet. The others may still be lost in the storm. I'll keep the beacon lit so they can find shelter.",
            "Andrea: I found a map here. Take it and open it; its markings should help you find the route ahead.",
            "Hunter: Then I'll follow the map and go on alone. I'll come back for you.",
            "Andrea: Be careful, Hunter. The ice ahead may not be as solid as it looks."
             }; 
            
            dialogueManager.SetSentences(dialogue); 
            dialogueManager.StartCoroutine(dialogueManager.TypeDialogue()); 

            Destroy(GetComponent<BoxCollider2D>(), 5f);  
        }
    }
}
