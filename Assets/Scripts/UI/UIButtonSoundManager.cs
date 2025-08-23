using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Plays a click sound whenever any UI Button in the scene is pressed.
/// Automatically adds an AudioSource if not present.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class UIButtonSoundManager : MonoBehaviour
{
    [Header("Click Sound")]
    [SerializeField] private AudioClip clickSound;

    private AudioSource audioSource;

    private void Awake()
    {
        // Add or get AudioSource
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;

        // Automatically find all buttons in the scene and attach click sound
        Button[] buttons = FindObjectsByType<Button>(FindObjectsSortMode.None);
        foreach (Button button in buttons)
        {
            button.onClick.AddListener(PlayClick);
        }
    }

    /// <summary>
    /// Play the configured click sound once.
    /// </summary>
    private void PlayClick()
    {
        if (clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
}
