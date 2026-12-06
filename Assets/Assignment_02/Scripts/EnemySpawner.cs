using UnityEngine;

// Spawns one random enemy type (Normal / Strong) at a point defined in the scene.
public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public Transform spawnPoint;
    public CombatGameManager gameManager;

    private void Start()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError("EnemySpawner: Assign the Normal and Strong enemy prefabs.");
            return;
        }

        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        if (prefab == null)
        {
            Debug.LogError("EnemySpawner: One of the enemy prefab slots is empty.");
            return;
        }

        if (spawnPoint == null)
            Debug.LogWarning("EnemySpawner: Spawn Point is not assigned. Spawning at the spawner position.");

        Vector3 position = spawnPoint != null ? spawnPoint.position : transform.position;
        GameObject enemy = Instantiate(prefab, position, Quaternion.identity);
        Debug.Log("Spawned enemy: " + prefab.name);

        CombatHealth enemyHealth = enemy.GetComponent<CombatHealth>();
        if (enemyHealth == null)
        {
            Debug.LogError("EnemySpawner: Spawned enemy is missing CombatHealth.");
            return;
        }

        if (gameManager != null)
            gameManager.SetEnemy(enemyHealth);
        else
            Debug.LogError("EnemySpawner: Game Manager is not assigned.");
    }
}
