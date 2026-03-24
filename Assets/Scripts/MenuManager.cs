using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        // Assuming your main level is the next scene in Build Settings
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame()
    {
        // This will work in a build, not in the editor
        Application.Quit();
        Debug.Log("Quit Game"); // So you see it in the editor
    }
}
