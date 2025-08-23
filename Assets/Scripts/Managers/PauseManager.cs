using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles pausing and resuming the game.
/// Shows/hides the pause overlay and manages Time.timeScale.
/// </summary>
public class PauseManager : MonoBehaviour
{
    [Header("UI Elements")]
    [Tooltip("Overlay shown when the game is paused.")]
    [SerializeField] private GameObject pauseOverlay;

    private bool isPaused = false;

    #region Unity Callbacks
    private void Start()
    {
        // Ensure the pause overlay is hidden at the start
        if (pauseOverlay != null)
            pauseOverlay.SetActive(false);
        else
            Debug.LogWarning("Pause overlay is not assigned in PauseManager.");
    }
    #endregion

    #region Pause Control
    /// <summary>
    /// Toggles the paused state of the game.
    /// </summary>
    public void TogglePause()
    {
        isPaused = !isPaused;

        Time.timeScale = isPaused ? 0f : 1f;

        if (pauseOverlay != null)
            pauseOverlay.SetActive(isPaused);
    }

    /// <summary>
    /// Returns to the Main Menu and resumes time.
    /// </summary>
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
    #endregion
}
