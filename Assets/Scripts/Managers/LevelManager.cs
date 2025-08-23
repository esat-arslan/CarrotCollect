using UnityEngine;

/// <summary>
/// Manages level setup: spawns enemies and collectibles based on LevelData,
/// ensuring collectibles do not spawn too close to the player.
/// </summary>
public class LevelManager : MonoBehaviour
{
    [Header("Level Data")]
    [Tooltip("ScriptableObject containing enemy and collectible data.")]
    [SerializeField] private LevelData levelData;

    [Header("References")]
    [Tooltip("Prefab for collectibles (e.g., carrots).")]
    [SerializeField] private GameObject collectiblePrefab;

    [Tooltip("Player transform used to avoid spawning collectibles too close.")]
    [SerializeField] private Transform player;

    [Header("Spawn Bounds")]
    [SerializeField] private float minX = -20f;
    [SerializeField] private float maxX = 20f;
    [SerializeField] private float minY = -10f;
    [SerializeField] private float maxY = 10f;

    [Header("Safe Zone Around Player")]
    [SerializeField] private float safeZoneX = 10f;
    [SerializeField] private float safeZoneY = 7f;

    private void Start()
    {
        SpawnEnemies();
        SpawnCollectibles();
    }

    #region Spawning Methods
    /// <summary>
    /// Spawns all enemies in the level based on LevelData.
    /// </summary>
    private void SpawnEnemies()
    {
        foreach (EnemySpawnData enemyData in levelData.enemies)
        {
            for (int i = 0; i < enemyData.count; i++)
            {
                Vector3 spawnPos = GetValidSpawnPosition();

                Instantiate(enemyData.enemyPrefab, spawnPos, Quaternion.identity);
            }
        }
    }

    /// <summary>
    /// Spawns all collectibles in the level based on LevelData,
    /// avoiding a safe zone around the player.
    /// </summary>
    private void SpawnCollectibles()
    {
        for (int i = 0; i < levelData.collectibleCount; i++)
        {
            Vector3 spawnPos = GetValidSpawnPosition();
            Instantiate(collectiblePrefab, spawnPos, Quaternion.identity);
        }
    }

    /// <summary>
    /// Returns a valid position for collectibles that is outside the player's safe zone.
    /// </summary>
    /// <returns>Valid spawn position.</returns>
    private Vector3 GetValidSpawnPosition()
    {
        Vector3 pos;
        Vector3 playerPos = player.position;

        do
        {
            pos = new Vector3(
                Random.Range(minX, maxX),
                Random.Range(minY, maxY),
                0
            );
        } while (Mathf.Abs(pos.x - playerPos.x) <= safeZoneX &&
                 Mathf.Abs(pos.y - playerPos.y) <= safeZoneY);

        return pos;
    }
    #endregion
}
