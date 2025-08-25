using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles level selection UI and scene transitions.
/// </summary>
public class LevelSelect : MonoBehaviour
{
    [Header("Level Data")]
    [Tooltip("The LevelData object containing the scene name to load.")]
    public LevelData levelData;

    /// <summary>
    /// Loads the level associated with this LevelData.
    /// </summary>
    public void LoadLevel()
    {
        if (levelData != null && !string.IsNullOrEmpty(levelData.sceneName))
        {
            SceneManager.LoadScene(levelData.sceneName);
        }
        else
        {
            Debug.LogWarning("LevelData is not set or sceneName is empty.");
        }
    }

    /// <summary>
    /// Loads the Level Select menu scene.
    /// </summary>
    public void PressPlay()
    {
        SceneManager.LoadScene("LevelSelect");
    }

    /// <summary>
    /// Loads the Main Menu scene.
    /// </summary>
    public void MainMenu()
    {
        Debug.Log("Main menu pressed");
        SceneManager.LoadScene("MainMenu");
    }


    public void ExitGame()
    {
        Application.Quit();
    }
}
