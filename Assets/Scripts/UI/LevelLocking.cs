using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Manages level selection buttons, locks/unlocks levels based on PlayerPrefs,
/// and handles level loading.
/// </summary>
public class LevelLocking : MonoBehaviour
{
    [Header("Level Buttons")]
    [Tooltip("Assign all level buttons in the scene in order.")]
    public Button[] levelButtons;

    private int unlockedLevel;

    #region Unity Callbacks
    private void Start()
    {
        unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        // Set interactable state and lock icon for each button
        for (int i = 0; i < levelButtons.Length; i++)
        {
            bool isUnlocked = i + 1 <= unlockedLevel;
            levelButtons[i].interactable = isUnlocked;

            // Show or hide lock icon if exists
            levelButtons[i].transform.Find("Lock")?.gameObject.SetActive(!isUnlocked);
        }
    }
    #endregion

    #region Level Management
    /// <summary>
    /// Unlocks the next level if the given level is higher than or equal to the current unlocked level.
    /// </summary>
    /// <param name="level">The level completed by the player.</param>
    public void UnlockNextLevel(int level)
    {
        int currentUnlocked = PlayerPrefs.GetInt("UnlockedLevel", 1);
        Debug.Log($"UnlockNextLevel called with level={level}, currentUnlocked={currentUnlocked}");

        if (level >= currentUnlocked)
        {
            PlayerPrefs.SetInt("UnlockedLevel", level + 1);
            PlayerPrefs.Save();
            Debug.Log($"Next level unlocked: {level + 1}");
        }
        else
        {
            Debug.Log("No new level unlocked");
        }
    }

    /// <summary>
    /// Loads the scene with the specified name.
    /// </summary>
    /// <param name="sceneName">Name of the scene to load.</param>
    public void LoadLevel(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
    #endregion
}
