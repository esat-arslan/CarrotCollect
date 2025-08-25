using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles the Game Over UI functionality, including replaying the last scene
/// and returning to the main menu.
/// </summary>
public class GameOverUI : MonoBehaviour
{
    // Stores the last scene name to allow replay
    private static string lastSceneName;

    /// <summary>
    /// Sets the last played scene name for replay purposes.
    /// </summary>
    /// <param name="sceneName">Name of the last scene</param>
    public static void SetLastScene(string sceneName)
    {
        lastSceneName = sceneName;
    }

    /// <summary>
    /// Reloads the last scene stored.
    /// </summary>
    public void PlayAgain()
    {
        Debug.Log("Clicked");
        if (!string.IsNullOrEmpty(lastSceneName))
        {
            SceneManager.LoadScene(lastSceneName);
        }
        else
        {
            Debug.LogWarning("No last scene stored. Cannot replay.");
        }
    }

    /// <summary>
    /// Loads the Main Menu scene.
    /// </summary>
    public void GoHome()
    {
        Debug.Log("GoHome");
        SceneManager.LoadScene("MainMenu");
    }
}
