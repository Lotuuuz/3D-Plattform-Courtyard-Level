using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Score System")]
    [SerializeField] private TMP_Text scoreCountText;
    private int score = 0;




    private void Start()
    {

        scoreCountText.text = score.ToString();
    }

    public void AddScore(int amount)
    {
        score += amount;
        scoreCountText.text = score.ToString();
    }




    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}