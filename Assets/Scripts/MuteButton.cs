using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles muting/unmuting game audio and updating the button sprite accordingly.
/// Saves mute state using PlayerPrefs.
/// </summary>
[RequireComponent(typeof(Button))]
public class MuteButton : MonoBehaviour
{
    [Header("Button Sprites")]
    [Tooltip("Sprite shown when sound is on.")]
    [SerializeField] private Sprite soundOnSprite;

    [Tooltip("Sprite shown when sound is off.")]
    [SerializeField] private Sprite soundOffSprite;

    private bool isMuted = false;
    private Button button;

    #region Unity Callbacks
    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void Start()
    {
        // Load saved mute state (0 = unmuted, 1 = muted)
        isMuted = PlayerPrefs.GetInt("Muted", 0) == 1;
        UpdateSound();
    }
    #endregion

    #region Audio Control
    /// <summary>
    /// Updates the global audio volume and button sprite based on mute state.
    /// </summary>
    private void UpdateSound()
    {
        AudioListener.volume = isMuted ? 0f : 1f;
        button.image.sprite = isMuted ? soundOffSprite : soundOnSprite;
    }

    /// <summary>
    /// Toggles the mute state and saves it using PlayerPrefs.
    /// Call this method from the button's OnClick event.
    /// </summary>
    public void ToggleSound()
    {
        isMuted = !isMuted;
        PlayerPrefs.SetInt("Muted", isMuted ? 1 : 0);
        PlayerPrefs.Save();

        UpdateSound();
    }
    #endregion
}
