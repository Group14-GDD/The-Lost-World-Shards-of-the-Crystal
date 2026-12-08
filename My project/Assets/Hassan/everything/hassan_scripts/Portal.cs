
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    public GameObject completionPanel;
    public string nextSceneName;
    public float completionMessageDuration = 3f;

    private bool playerNearby;
    private bool levelCompleted;

    private Rigidbody2D playerRb;
    private RigidbodyConstraints2D originalConstraints;

    void Start()
    {
        completionPanel.SetActive(false);
    }

    void Update()
    {
        if (playerNearby && !levelCompleted && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(CompleteLevel());
        }
    }

    IEnumerator CompleteLevel()
    {
        levelCompleted = true;
        completionPanel.SetActive(true);

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            playerRb = player.GetComponent<Rigidbody2D>();

            if (playerRb != null)
            {
                originalConstraints = playerRb.constraints;
                playerRb.velocity = Vector2.zero;
                playerRb.constraints = RigidbodyConstraints2D.FreezeAll;
            }
        }

        yield return new WaitForSeconds(completionMessageDuration);

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning("Next scene name has not been assigned yet.");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }
}
