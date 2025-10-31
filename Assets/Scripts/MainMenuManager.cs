using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Important: for TextMeshProUGUI references

public class MainMenuManager : MonoBehaviour
{
    public string gameSceneName = "Flappy";
    private const string HighScoreKey = "FlappyHighScore"; // Same key as in GameManager

    [Header("UI Panels")]
    public GameObject mainMenuPanel;    // Drag your MainMenuPanel here
    public GameObject highScorePanel;   // Drag your HighScorePanel here
    // public GameObject optionsPanel;    // Add if you have an options panel

    [Header("High Score Display")]
    public TextMeshProUGUI displayedHighScoreText; // Drag your 'DisplayedHighScoreText' here

    [Header("Audio Settings")]
    public AudioSource uiAudioSource; // Add an AudioSource to MainMenuManager GameObject
    public AudioClip buttonClickSFX;

    void Awake()
    {
        Time.timeScale = 1f;

        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (highScorePanel != null) highScorePanel.SetActive(false);

        uiAudioSource = GetComponent<AudioSource>();
        if (uiAudioSource == null)
        {
            Debug.LogWarning("MainMenuManager is missing an AudioSource component for UI SFX.");
        }
    }
    public void PlayButtonClickSFX()
    {
        if (uiAudioSource != null && buttonClickSFX != null)
        {
            uiAudioSource.PlayOneShot(buttonClickSFX);
        }
    }
    public void StartGame()
    {
        PlayButtonClickSFX();
        Debug.Log("Loading Game Scene: " + gameSceneName);
        SceneManager.LoadScene(gameSceneName);
    }

    public void ShowHighScoreScreen()
    {
        PlayButtonClickSFX();
        Debug.Log("Displaying High Scores...");

        // Deactivate main menu and activate high score panel
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (highScorePanel != null) highScorePanel.SetActive(true);

        // Fetch and display the high score
        int loadedHighScore = PlayerPrefs.GetInt(HighScoreKey, 0); // Default to 0 if no high score saved
        if (displayedHighScoreText != null)
        {
            displayedHighScoreText.text = loadedHighScore.ToString();
        }
        else
        {
            Debug.LogWarning("DisplayedHighScoreText is not assigned in MainMenuManager!");
        }
    }

    // Called when the "BACK" button in the High Score panel is pressed
    public void BackToMainMenu()
    {
        PlayButtonClickSFX();
        Debug.Log("Returning to Main Menu.");
        if (highScorePanel != null) highScorePanel.SetActive(false);
        // if (optionsPanel != null) optionsPanel.SetActive(false); // If you have other panels
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    public void QuitGame()
    {
        PlayButtonClickSFX();
        Debug.Log("Quitting Application.");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}