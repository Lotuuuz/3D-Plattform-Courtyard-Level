using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToPauseMenu : MonoBehaviour
{
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("PauseMenu"); //  navnet på scenen 
    }
}
