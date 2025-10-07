using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileManager : MonoBehaviour
{
    [Header("Tilemap Settings Plowed")]
    public Tilemap groundTile;
    public RuleTile plowedUI;
    [Header("Tilemap Settings Wall")]
    public Tilemap destroyWallMap;
    [Header("Wall Spawn Settings")]
    public CoreSpawn[] coreSpawns;

    [HideInInspector]
    [Header("Preview Settings")]
    public SpriteRenderer previewRenderer;
    private Vector3Int _currentTilePosition;
    [HideInInspector]
    public bool isActive = false;
    private List<Vector3Int> plowedTiles = new List<Vector3Int>();
    private List<(Vector3Int position, RuleTile tileType)> wallTiles = new List<(Vector3Int, RuleTile)>();

    [ContextMenu("Clear Wall Tiles Data")]
    public void ClearWallTilesData()
    {
        // Очищаем сохраненные данные о стенах
        foreach (CoreSpawn spawn in coreSpawns)
        {
            string uniqueId = $"WallSpawn_{spawn.gridPosition.x}_{spawn.gridPosition.y}_{spawn.NameCore}";
            PlayerPrefs.DeleteKey(uniqueId);
        }
        // Очищаем общие данные о стенах
        PlayerPrefs.DeleteKey("WallTiles");
        PlayerPrefs.Save();
    }

    [System.Serializable]
    public struct CoreSpawn
    {
        public string NameCore;
        public RuleTile wallTile;
        public Vector3Int gridPosition; 
        public Vector3Int gridSize;     
        public bool onStartGame;
        public GameObject triggerSpawn;

        public List<Vector3Int> GetAllowedPositions()
        {
            List<Vector3Int> positions = new List<Vector3Int>();
            for (int x = 0; x < gridSize.x; x++)
            {
                for (int y = 0; y < gridSize.y; y++)
                {
                    for (int z = 0; z < gridSize.z; z++)
                    {
                        positions.Add(gridPosition + new Vector3Int(x, y, z));
                    }
                }
            }
            return positions;
        }
    }
    [System.Serializable]
    private class WallTilesData
    {
        public List<Vector3Int> tiles = new List<Vector3Int>();
        public List<string> tileTypes = new List<string>();
    }
    [System.Serializable]
    private class PlowedTilesData
    {
        public List<Vector3Int> tiles = new List<Vector3Int>();
    }

    private void Start()
    {
        if (groundTile == null)
        {
            Debug.LogError("groundTile не назначен в инспекторе TileManager");
            return;
        }

        GameObject previewObj = new GameObject("TilePreview");
        previewObj.transform.SetParent(transform);
        previewRenderer = previewObj.AddComponent<SpriteRenderer>();
        previewRenderer.sprite = CreatePreviewSprite();
        previewRenderer.sortingOrder = 1;
        previewRenderer.enabled = false;
        SpawnWallTiles();
    }
    private void SpawnWallTiles()
    {
        if (destroyWallMap == null)
        {
            Debug.LogError("destroyWallMap не назначен");
            return;
        }
        foreach (CoreSpawn spawn in coreSpawns)
        {
            if (spawn.onStartGame)
            {
                string uniqueId = $"WallSpawn_{spawn.gridPosition.x}_{spawn.gridPosition.y}_{spawn.NameCore}";
                bool hasBeenSpawned = PlayerPrefs.GetInt(uniqueId, 0) == 1;
                if (!hasBeenSpawned)
                {
                    List<Vector3Int> positions = spawn.GetAllowedPositions();
                    foreach (Vector3Int position in positions)
                    {
                        destroyWallMap.SetTile(position, spawn.wallTile);
                        wallTiles.Add((position, spawn.wallTile));
                    }

                    PlayerPrefs.SetInt(uniqueId, 1);
                    PlayerPrefs.Save();
                }
            }
        }
    }
    public void SaveWallTiles()
    {
        WallTilesData wallData = new WallTilesData();
        BoundsInt bounds = destroyWallMap.cellBounds;
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int position = new Vector3Int(x, y, 0);
                RuleTile tile = destroyWallMap.GetTile(position) as RuleTile;
                if (tile != null)
                {
                    wallData.tiles.Add(position);
                    wallData.tileTypes.Add(tile.name);
                }
            }
        }
        string json = JsonUtility.ToJson(wallData);
        PlayerPrefs.SetString("WallTiles", json);
        PlayerPrefs.Save();
    }
    public void LoadWallTiles()
    {
        if (PlayerPrefs.HasKey("WallTiles"))
        {
            string json = PlayerPrefs.GetString("WallTiles");
            WallTilesData data = JsonUtility.FromJson<WallTilesData>(json);

            foreach (var (position, _) in wallTiles)
            {
                destroyWallMap.SetTile(position, null);
            }
            wallTiles.Clear();

            for (int i = 0; i < data.tiles.Count; i++)
            {
                Vector3Int position = data.tiles[i];

                string tileTypeName = data.tileTypes[i];

                RuleTile tileType = FindRuleTileByName(tileTypeName);
                if (tileType != null)
                {
                    Debug.Log("Установка тайла");
                    destroyWallMap.SetTile(position, tileType);
                    wallTiles.Add((position, tileType));
                }
                else
                {
                    Debug.LogWarning($"Не найден RuleTile по имени {tileTypeName}");
                }
            }
        }
        else
        {
            Debug.Log("Ключ 'WallTiles' в PlayerPrefs не найден");
        }
    }

    private RuleTile FindRuleTileByName(string name)
    {
        if (string.IsNullOrEmpty(name)) return null;

        foreach (CoreSpawn spawn in coreSpawns)
        {
            if (spawn.wallTile != null && spawn.wallTile.name == name)
            {
                return spawn.wallTile;
            }
        }

        Debug.LogWarning($"RuleTile с именем {name} не найден");
        return null;
    }
    public void PlowTile(Vector3Int position)
    {
        if (groundTile == null)
        {
            Debug.LogError("groundTile не назначен в TileManager");
            return;
        }
        if (plowedUI == null)
        {
            Debug.LogError("plowedUI не назначен в TileManager");
            return;
        }
        if (!IsPlowedTile(position))
        {
            groundTile.SetTile(position, plowedUI);
            if (!plowedTiles.Contains(position))
            {
                plowedTiles.Add(position);
            }
        }
    }
    public void SavePlowedTiles()
    {
        string json = JsonUtility.ToJson(new PlowedTilesData { tiles = plowedTiles });
        PlayerPrefs.SetString("PlowedTiles", json);
        PlayerPrefs.Save();
    }
    public void LoadPlowedTiles()
    {
        if (PlayerPrefs.HasKey("PlowedTiles"))
        {
            string json = PlayerPrefs.GetString("PlowedTiles");
            PlowedTilesData data = JsonUtility.FromJson<PlowedTilesData>(json);
            foreach (Vector3Int position in data.tiles)
            {
                PlowTile(position);
            }
        }
    }
    public void RemovePlowedTile(Vector3Int position)
    {
        if (groundTile == null || !IsPlowedTile(position))
        {
            return;
        }

        Vector2 worldPosition = new Vector2(position.x + 0.5f, position.y + 0.5f);
        Collider2D[] colliders = Physics2D.OverlapCircleAll(worldPosition, 0.4f);
        foreach (Collider2D collider in colliders)
        {
            if (collider.TryGetComponent<GrowingObject>(out var growingObject))
            {
                growingObject.DeletGrowObject();
                break;
            }
        }
        groundTile.SetTile(position, null);
        plowedTiles.Remove(position);
    }
    public void RemoveTileExtraction(Vector3Int position)
    {
        if (groundTile == null) return;

        RuleTile currentTile = GetTile(position);
        if (currentTile != null)
        {
            groundTile.SetTile(position, null);
            if (plowedTiles.Contains(position))
            {
                plowedTiles.Remove(position);
            }
        }
    }

    private Sprite CreatePreviewSprite()
    {
        Texture2D texture = new Texture2D(32, 32);
        Color[] colors = new Color[32 * 32];

        // Белый контур
        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                if (x == 0 || x == 31 || y == 0 || y == 31)
                {
                    colors[y * 32 + x] = Color.white;
                }
                else
                {
                    colors[y * 32 + x] = Color.clear;
                }
            }
        }

        texture.SetPixels(colors);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
    }
    public void ShowPreview(Vector3Int position)
    {
        _currentTilePosition = position;
        transform.position = new Vector3(position.x + 0.5f, position.y + 0.5f, 0);
        previewRenderer.enabled = true;
        isActive = true;
    }
    public void HidePreview()
    {
        previewRenderer.enabled = false;
        isActive = false;
    }
    public bool IsPlowedTile(Vector3Int position)
    {
        if (groundTile == null) return false;
        return groundTile.GetTile(position) == plowedUI;
    }
    public RuleTile GetTile(Vector3Int position)
    {
        if (groundTile == null) return null;
        return groundTile.GetTile(position) as RuleTile;
    }
}