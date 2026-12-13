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

    private readonly Queue<Transform> tiles = new Queue<Transform>();
    private float nextTileZ;

    private void Start()
    {
        if (player == null || trackStart == null || tilePrefab == null)
        {
            Debug.LogError("Assign Player, Track Start, and Tile Prefab.", this);
            enabled = false;
            return;
        }

        if (tileLength <= 0f || tilesAhead < 0 || tilesBehind < 0)
        {
            Debug.LogError("Tile Length must be positive; tile counts cannot be negative.", this);
            enabled = false;
            return;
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

            tiles.Enqueue(oldestTile);
            nextTileZ += tileLength;
        }
    }
}