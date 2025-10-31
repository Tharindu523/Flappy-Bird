using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections; // Required for Coroutines

public class GameManager : MonoBehaviour
{
    public static GameManager I;

    [Header("In-Game UI")]
    public TextMeshProUGUI scoreText; // Displays current score while playing

    [Header("Game Over UI")]
    public GameObject gameOverUI;       
    public TextMeshProUGUI currentScoreText; 
    public TextMeshProUGUI highScoreText;

    [Header("Audio Settings")]
    public AudioSource bgmAudioSource;      
    public AudioClip backgroundMusic;       
    public AudioSource gameOverMusicAudioSource; 
    public AudioClip gameOverMusic;

    [Header("Game Over Delay")]
    public float gameOverDelay = 0.05f;

    [Header("Game References")]
    public Bird birdScript;

    private int score;
    private int highScore;
    public bool gameOver { get; private set; }
    private const string HighScoreKey = "FlappyHighScore"; 

    void Awake()
    {
        if (I == null)
        {
            I = this;
        }
        else
        {
            Destroy(gameObject);
        }

        Time.timeScale = 1f; 
        gameOverUI.SetActive(false); 

        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        score = 0;
        scoreText.text = score.ToString();
        gameOver = false;

        if (bgmAudioSource != null && backgroundMusic != null)
        {
            bgmAudioSource.clip = backgroundMusic;
            bgmAudioSource.loop = true; // Ensure it loops
            bgmAudioSource.Play();
        }

    }

    public void AddScore()
    {
        if (gameOver) return;
        score++;
        scoreText.text = score.ToString();
    }

    public void GameOver()
    {

        if (gameOver) return; 

        gameOver = true;

        // Disable the Bird's script immediately when game over is triggered
        if (birdScript != null)
        {
            birdScript.enabled = false;
        }

        if (bgmAudioSource != null)
        {
            bgmAudioSource.Stop();
        }

        StartCoroutine(ShowGameOverScreenAfterDelay());
    }

    IEnumerator ShowGameOverScreenAfterDelay()
    {
        yield return new WaitForSeconds(gameOverDelay);

        // Now, pause the game and show the UI
        Time.timeScale = 0f; // Pause the entire game

        // Check and Save High Score
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
            Debug.Log("New High Score: " + highScore);
        }

        // Update Game Over UI Text
        currentScoreText.text = score.ToString();
        highScoreText.text = highScore.ToString();

        // Display Game Over Screen
        scoreText.gameObject.SetActive(false); // Hide the main in-game score counter
        gameOverUI.SetActive(true);

        // Play Game Over Music (only once, after the delay)
        if (gameOverMusicAudioSource != null && gameOverMusic != null)
        {
            gameOverMusicAudioSource.PlayOneShot(gameOverMusic);
        }
    }

    public void Restart()
    {
        if (gameOverMusicAudioSource != null)
        {
            gameOverMusicAudioSource.Stop();
        }
        // Ensure time scale is reset to 1 before loading, in case it was 0 when called from a paused state
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Application.");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

}