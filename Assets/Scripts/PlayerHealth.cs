using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;

    public GameObject gameOverUI;   // Assign your GameOverPanel here
    public Text healthText;         // Assign your HP text here

    public Image[] hearts;          // Assign your 3 heart images here

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
        UpdateHearts();
    }

    public void TakeDamage()
    {
        currentHealth--;
        UpdateHealthUI();
        UpdateHearts();
        Debug.Log("Player HP: " + currentHealth);

        if (currentHealth > 0)
        {
            RespawnOrRestart();
        }
        else
        {
            ShowGameOver();
        }
    }

    void RespawnOrRestart()
    {
        if (CheckpointManager.hasCheckpoint)
        {
            // Respawn at checkpoint
            CharacterController cc = GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            transform.position = CheckpointManager.lastCheckpoint + Vector3.up * 2f;

            if (cc != null) cc.enabled = true;
        }
        else
        {
            // No checkpoint → restart scene but KEEP current HP
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void ShowGameOver()
    {
        Time.timeScale = 0f;
        gameOverUI.SetActive(true);
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
            healthText.text = "HP: " + currentHealth;
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].enabled = i < currentHealth;
        }
    }
}
