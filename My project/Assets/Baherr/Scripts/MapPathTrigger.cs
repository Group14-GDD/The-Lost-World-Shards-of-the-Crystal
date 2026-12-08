using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MapPathTrigger : MonoBehaviour
{
    public TextMeshProUGUI MapText;
    public TextMeshProUGUI MapDescription;
    public GameObject MapPanel;

    private void Start()
    {
        MapPanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        MapText.text = "<color=#7DEBFF><b>THE PATH AHEAD</b></color>";

        MapDescription.text =
            "Take the rising platform to reach the upper route. " +
            "The Crystal Guard is waiting ahead, so avoid its attacks and escape. " +
            "At the summit, collect the Frozen Crystal Shard, then ride the lift " +
            "to reach the next level.";

        MapPanel.SetActive(true);
    }

    public void CloseMap()
    {
        MapPanel.SetActive(false);
    }
}
