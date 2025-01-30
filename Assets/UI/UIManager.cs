using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject loadingPanel;
    public GameObject settingsPanel;
    public GameObject gameOverPanel;
    public GameObject pauseMenuPanel;

    [Header("In-Game UI Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText; // New high score text
    public Slider fuelSlider;
    public TextMeshProUGUI coinsText;

    private int score = 0;
    private int coins = 0;
    private int highScore = 0;

    private void Start()
    {
        ShowMainMenu();
        LoadHighScore();
    }

    public void ShowMainMenu()
    {
        SetPanelActive(mainMenuPanel, true);
        SetPanelActive(loadingPanel, false);
        SetPanelActive(settingsPanel, false);
        SetPanelActive(gameOverPanel, false);
        SetPanelActive(pauseMenuPanel, false);
    }

    public void StartGame()
    {
        Debug.Log("StartGame button clicked");
        score = 0; // Reset score at the start of the game
        UpdateScore(score);
        StartCoroutine(LoadGameSceneAsync("TestScene")); // Replace with your game scene name
    }

    private IEnumerator LoadGameSceneAsync(string sceneName)
    {
        SetPanelActive(mainMenuPanel, false);
        SetPanelActive(loadingPanel, true);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;

        while (!asyncLoad.isDone)
        {
            if (asyncLoad.progress >= 0.9f)
            {
                yield return new WaitForSeconds(1f); // Simulate a delay
                asyncLoad.allowSceneActivation = true;
            }

            yield return null;
        }
    }

    public void OpenSettings()
    {
        Debug.Log("OpenSettings button clicked");
        SetPanelActive(settingsPanel, true);
    }

    public void CloseSettings()
    {
        Debug.Log("CloseSettings button clicked");
        SetPanelActive(settingsPanel, false);
    }

    public void ShowGameOver()
    {
        Debug.Log("GameOver");
        SetPanelActive(gameOverPanel, true);
        CheckAndSetHighScore();
    }

    public void UpdateScore(int newScore)
    {
        score = newScore;
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }
    }

    public void UpdateCoins(int collectedCoins)
    {
        coins = collectedCoins;
        if (coinsText != null)
        {
            coinsText.text = $"Coins: {coins}";
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        SetPanelActive(pauseMenuPanel, true);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        SetPanelActive(pauseMenuPanel, false);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        score = 0; // Reset score on restart
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu"); // Replace with your main menu scene name
    }

    private void SetPanelActive(GameObject panel, bool isActive)
    {
        if (panel != null)
        {
            panel.SetActive(isActive);
        }
    }

    private void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (highScoreText != null)
        {
            highScoreText.text = $"High Score: {highScore}";
        }
    }

    public void CheckAndSetHighScore()
    {
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
        if (highScoreText != null)
        {
            highScoreText.text = $"High Score: {highScore}";
        }
    }

    public int GetCoins()
    {
        return coins;
    }
}
