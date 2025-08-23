using UnityEngine;

/// <summary>
/// Defines the data for a single enemy type to spawn in a level.
/// </summary>
[System.Serializable]
public class EnemySpawnData
{
    [Tooltip("Enemy prefab to spawn in the level.")]
    public GameObject enemyPrefab;

    [Tooltip("Number of this enemy type to spawn.")]
    public int count;
}

/// <summary>
/// ScriptableObject that stores all data for a level, including enemies and collectibles.
/// </summary>
[CreateAssetMenu(fileName = "LevelData", menuName = "Game/LevelData")]
public class LevelData : ScriptableObject
{
    [Header("Level Info")]
    [Tooltip("The name of the scene associated with this level.")]
    public string sceneName;

    [Header("Enemies")]
    [Tooltip("List of enemies to spawn in this level.")]
    public EnemySpawnData[] enemies;

    [Header("Collectibles")]
    [Tooltip("Total number of collectibles (e.g., carrots) in this level.")]
    public int collectibleCount;
}
