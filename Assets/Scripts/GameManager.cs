using UnityEngine;

/// <summary>
/// Singleton GameManager that handles level unlocking and persistence.
/// Persists across scenes and ensures only one instance exists.
/// </summary>
public class GameManager : MonoBehaviour
{
    // Singleton instance
    public static GameManager Instance { get; private set; }

    #region Unity Callbacks
    private void Awake()
    {
        // Singleton pattern: ensure only one instance
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Persist across scenes
        }
        else
        {
            Destroy(gameObject); // Destroy duplicate
        }
    }
    #endregion

    #region Level Management
    /// <summary>
    /// Unlocks the next level if the current level is equal or higher than the previously unlocked level.
    /// </summary>
    /// <param name="level">The current level number completed by the player.</param>
    public void UnlockNextLevel(int level)
    {
        int unlocked = PlayerPrefs.GetInt("UnlockedLevel", 1);
        Debug.Log($"Current unlocked level: {unlocked}");

        if (level >= unlocked)
        {
            PlayerPrefs.SetInt("UnlockedLevel", level + 1);
            PlayerPrefs.Save();
            Debug.Log("Next level unlocked: " + (level + 1));
        }
    }

    /// <summary>
    /// Returns the highest unlocked level for the player.
    /// Defaults to 1 if no data is saved.
    /// </summary>
    /// <returns>Unlocked level number</returns>
    public int GetUnlockedLevel()
    {
        return PlayerPrefs.GetInt("UnlockedLevel", 1);
    }
    #endregion

}
