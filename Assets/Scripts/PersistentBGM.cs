using UnityEngine;

/// <summary>
/// Ensures a single instance of background music persists across scenes.
/// Prevents multiple copies of the same audio from playing.
/// </summary>
public class PersistentBGM : MonoBehaviour
{
    private static PersistentBGM instance;

    private void Awake()
    {
        // If another instance exists, destroy this one
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Set the instance and make it persistent across scenes
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
