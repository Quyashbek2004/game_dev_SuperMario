using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Vector2 spawnAreaMin; // Bottom-left of walkable area
    public Vector2 spawnAreaMax; // Top-right of walkable area
    public int enemyCount = 3;

    void Start() {
        for (int i = 0; i < enemyCount; i++) {
            Vector2 randomPos = new Vector2(
                Random.Range(spawnAreaMin.x, spawnAreaMax.x),
                Random.Range(spawnAreaMin.y, spawnAreaMax.y)
            );
            Instantiate(enemyPrefab, randomPos, Quaternion.identity);
        }
    }
}