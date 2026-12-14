using System.Collections.Generic;
using UnityEngine;

public class EndlessTrackGenerator : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform trackStart;
    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private float tileLength = 30f;
    [SerializeField] private int tilesAhead = 4;
    [SerializeField] private int tilesBehind = 2;
    [SerializeField, Min(0)] private int safeTilesAtStart = 2;
    [SerializeField] private GameObject[] obstaclePrefabs;

    private readonly Queue<Transform> tiles = new Queue<Transform>();
    private readonly Dictionary<Transform, GameObject> spawnedObstacles =
        new Dictionary<Transform, GameObject>();

    private float nextTileZ;
    private int lastObstacleIndex = -1;

    private void Start()
    {
        if (player == null || trackStart == null || tilePrefab == null)
        {
            Debug.LogError("Assign Player, Track Start, and Tile Prefab.", this);
            enabled = false;
            return;
        }

        if (tileLength <= 0f || tilesAhead < 0 || tilesBehind < 0 ||
            safeTilesAtStart < 0)
        {
            Debug.LogError(
                "Tile Length must be positive; tile counts and Safe Tiles At Start cannot be negative.",
                this);
            enabled = false;
            return;
        }

        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0)
        {
            Debug.LogError("Add at least one obstacle prefab to the list.", this);
            enabled = false;
            return;
        }

        for (int i = 0; i < obstaclePrefabs.Length; i++)
        {
            if (obstaclePrefabs[i] == null)
            {
                Debug.LogError("Fill every slot in the Obstacle Prefabs list.", this);
                enabled = false;
                return;
            }
        }

        int tileCount = tilesAhead + tilesBehind + 1;
        float firstTileZ = trackStart.position.z - tilesBehind * tileLength;
        nextTileZ = firstTileZ + tileCount * tileLength;

        for (int i = 0; i < tileCount; i++)
        {
            Vector3 position = trackStart.position;
            position.z = firstTileZ + i * tileLength;

            GameObject tile = Instantiate(
                tilePrefab, position, trackStart.rotation, transform);

            tiles.Enqueue(tile.transform);
            bool isSafeStartTile =
                i >= tilesBehind && i - tilesBehind < safeTilesAtStart;
            if (!isSafeStartTile)
            {
                SpawnObstacle(tile.transform);
            }
        }
    }

    private void Update()
    {
        float recycleDistance = (tilesBehind + 1) * tileLength;

        while (tiles.Count > 0 &&
               player.position.z - tiles.Peek().position.z > recycleDistance)
        {
            Transform oldestTile = tiles.Dequeue();
            Vector3 position = oldestTile.position;
            position.z = nextTileZ;
            oldestTile.position = position;

            foreach (CoinPickup pickup in oldestTile.GetComponentsInChildren<CoinPickup>(true))
    pickup.ResetPickup();
            SpawnObstacle(oldestTile);

            tiles.Enqueue(oldestTile);
            nextTileZ += tileLength;
        }
    }

    private void SpawnObstacle(Transform tile)
    {
        Transform spawnPoint = tile.Find("ObstacleSpawnPoint");

        if (spawnPoint == null)
        {
            Debug.LogError(
                "Each tile prefab needs a direct child named ObstacleSpawnPoint.",
                tile);
            return;
        }

        int obstacleIndex = Random.Range(0, obstaclePrefabs.Length);

        if (obstaclePrefabs.Length > 1 && obstacleIndex == lastObstacleIndex)
        {
            obstacleIndex =
                (obstacleIndex + Random.Range(1, obstaclePrefabs.Length))
                % obstaclePrefabs.Length;
        }

        lastObstacleIndex = obstacleIndex;

        GameObject previousObstacle;
        if (spawnedObstacles.TryGetValue(tile, out previousObstacle) &&
            previousObstacle != null)
        {
            previousObstacle.SetActive(false);
            Destroy(previousObstacle);
        }

        GameObject obstacle = Instantiate(
            obstaclePrefabs[obstacleIndex],
            spawnPoint.position,
            spawnPoint.rotation);
        obstacle.transform.SetParent(tile, true);

        spawnedObstacles[tile] = obstacle;
    }
}