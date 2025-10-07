using UnityEngine;
using UnityEngine.Tilemaps;

public class ProceduralGenerationObjects : MonoBehaviour
{
    [Header("Spawn Settings")]
    public string Name;
    public GameObject objectPrefab;

    [Header("Procedural Generation Settings")]
    public float minSpawnRadius = 1f;
    public float maxSpawnRadius = 10f;
    public int minObjectsToSpawn = 3;
    public int maxObjectsToSpawn = 10;
    public Tilemap onThisMap;
    public float minDistanceBetweenObjects = 1f;
    private string _uniqueId;
    private bool _hasBeenDestroyed;
    private void Start()
    {
        if(!onThisMap) return;
        int objectsToSpawn = Random.Range(minObjectsToSpawn, maxObjectsToSpawn + 1);

        for (int i = 0; i < objectsToSpawn; i++)
        {
            Vector2 randomPosition = GetRandomSpawnPosition();
            if (randomPosition != Vector2.zero)
            {
                SpawnObject(randomPosition);
            }
        }
    }
    private Vector2 GetRandomSpawnPosition()
    {
            BoundsInt bounds = onThisMap.cellBounds;

            while (true)
            {
                int x = Random.Range(bounds.xMin, bounds.xMax);
                int y = Random.Range(bounds.yMin, bounds.yMax);
                Vector2Int position = new Vector2Int(x, y);
                if (IsValidSpawnPosition(position))
                {
                    return position;
                }
            }
    }
    private bool IsValidSpawnPosition(Vector2 position)
    {
        Vector3Int tilePosition = onThisMap.WorldToCell(position);
        if (!onThisMap.HasTile(tilePosition))
        {
            Debug.Log("Нет Тайла в этой ячейке");
            return false;
        }
        Collider2D[] nearbyObjects = Physics2D.OverlapCircleAll(position, minDistanceBetweenObjects);
        foreach (var obj in nearbyObjects)
        {
            if (obj.CompareTag("SpawnedObject"))
            {
                return false;
            }
        }
        return true;
    }
    private void SpawnObject(Vector2 position)
    {
        _uniqueId = $"SpawnObject_{position.x}_{position.y}_{Name}";
        _hasBeenDestroyed = PlayerPrefs.GetInt(_uniqueId, 0) == 1;
        if (!_hasBeenDestroyed && objectPrefab != null)
        {
            GameObject spawnedObject = Instantiate(objectPrefab, position, Quaternion.identity);
            spawnedObject.tag = "TestName";
            DestructibleObject destructible = spawnedObject.AddComponent<DestructibleObject>();
            destructible.spawnPointId = _uniqueId;
        }
    }
}
public class DestructibleObjectProcedural : MonoBehaviour
{
    public string spawnPointId;
    private void OnDestroy()
    {
        PlayerPrefs.SetInt(spawnPointId, 1);
        PlayerPrefs.Save();
    }
}
