using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Singleton class to manage background music (BGM) across all scenes.
/// Automatically plays music based on the current scene and persists across scene loads.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class BGMManager : MonoBehaviour
{
    // Singleton instance
    public static BGMManager Instance { get; private set; }

    [Header("Audio Clips")]
    [Tooltip("Background music for main menu, level select, and game over scenes.")]
    [SerializeField] private AudioClip mainMenuClip;
    
    [Tooltip("Background music for level scenes. First clip is used for all levels.")]
    [SerializeField] private AudioClip[] levelClips;

    private AudioSource audioSource;
    private string currentScene;

    #region Unity Callbacks

    private void Awake()
    {
        // Ensure only one instance persists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Setup AudioSource
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;

        // Subscribe to scene loaded event
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        // Unsubscribe to prevent memory leaks
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    #endregion

    #region Scene & Music Management

    /// <summary>
    /// Called whenever a new scene is loaded.
    /// Plays the appropriate music for the loaded scene.
    /// </summary>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        currentScene = scene.name;
        PlayMusicForScene(currentScene);
    }

    /// <summary>
    /// Determines and plays the appropriate music for a given scene.
    /// </summary>
    private void PlayMusicForScene(string sceneName)
    {
        AudioClip clipToPlay = null;

        // Main menu, level select, and game over scenes use mainMenuClip
        if (sceneName == "MainMenu" || sceneName == "LevelSelect" || sceneName == "GameOver")
        {
            clipToPlay = mainMenuClip;
        }
        // Levels start with "Level" and use the first clip from levelClips
        else if (sceneName.StartsWith("Level"))
        {
            if (levelClips != null && levelClips.Length > 0)
                clipToPlay = levelClips[0];
        }

        // Only change clip if it's different from current
        if (clipToPlay != null && audioSource.clip != clipToPlay)
        {
            audioSource.clip = clipToPlay;
            audioSource.Play();
        }
    }

    #endregion
}
