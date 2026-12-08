using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene(3); 
    }

    public void QuitGame()
    {
        Debug.Log("Game Quit!"); 
        Application.Quit();      
    }
}