using UnityEngine;
public class SpawnObjects : MonoBehaviour
{
    [Header("Spawn Settings Prefab")]
    public string Name;
    public GameObject objectPrefab;

    private string _uniqueId;
    private bool _hasBeenDestroyed;



    private void Start()
    {
        _uniqueId = $"SpawnObject_{transform.position.x}_{transform.position.y}_{Name}";

        _hasBeenDestroyed = PlayerPrefs.GetInt(_uniqueId, 0) == 1;
        if (!_hasBeenDestroyed && objectPrefab != null)
        {
            GameObject spawnedObject = Instantiate(objectPrefab, transform.position, Quaternion.identity);

            DestructibleObject destructible = spawnedObject.AddComponent<DestructibleObject>();
            destructible.spawnPointId = _uniqueId;
        }
    }
}
public class DestructibleObject : MonoBehaviour
{
    public string spawnPointId;
    private void OnDestroy()
    {
        PlayerPrefs.SetInt(spawnPointId, 1);
        PlayerPrefs.Save();
    }
}