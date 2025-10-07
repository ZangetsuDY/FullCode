using System.Collections.Generic;
using UnityEngine;
public class DropSystem : MonoBehaviour
{
    [Header("Default Drop")]
    public GameObject defaultDrop;
    public int amountDefault;
    [Range(0, 100)]
    public float defaultDropChance = 70f;
    [Header("Rare Drop")]
    public GameObject rareDrop;
    public int amountRare;
    [Range(0, 100)]
    public float rareDropChance = 25f;
    [Header("Ultra Rare Drop")]
    public GameObject ultraRareDrop;
    public int amountUltraRare;
    [Range(0, 100)]
    public float ultraRareDropChance = 5f;
    public void DropItem(Vector3 position)
    {
        float randomValue = Random.Range(0f, 100f);

        if (randomValue <= ultraRareDropChance && ultraRareDrop != null)
        {
            SpawnDrop(ultraRareDrop, amountUltraRare, position);
        }

        randomValue = Random.Range(0f, 100f);
        if (randomValue <= rareDropChance && rareDrop != null)
        {
            SpawnDrop(rareDrop, amountRare, position);
        }

        randomValue = Random.Range(0f, 100f);
        if (randomValue <= defaultDropChance && defaultDrop != null)
        {
            SpawnDrop(defaultDrop, amountDefault, position);
        }
    }
    private void SpawnDrop(GameObject itemPrefab, int amount, Vector3 position)
    {
        float minDropDistance = 0.2f;
        float maxDropDistance = 1f;
        float minDistanceBetweenDrops = 0.1f;
        List<Vector3> usedPositions = new List<Vector3>();
        for (int i = 0; i < amount; i++)
        {
            int maxAttempts = 10;
            Vector3 dropPosition = Vector3.zero;
            bool validPosition = false;
            while (!validPosition && maxAttempts > 0)
            {
                float randomDistance = Random.Range(minDropDistance, maxDropDistance);
                float randomAngle = Random.Range(-30f, 30f) * Mathf.Deg2Rad;
                Vector2 randomDirection = Quaternion.Euler(0, 0, randomAngle * Mathf.Rad2Deg) * Vector2.right;
                dropPosition = position + (Vector3)(randomDirection * randomDistance);
                validPosition = true;
                foreach (Vector3 usedPos in usedPositions)
                {
                    if (Vector3.Distance(dropPosition, usedPos) < minDistanceBetweenDrops)
                    {
                        validPosition = false;
                        break;
                    }
                }
                maxAttempts--;
            }
            if (validPosition)
            {
                usedPositions.Add(dropPosition);
                GameObject droppedItem = Instantiate(itemPrefab, dropPosition, itemPrefab.transform.rotation);
                if (droppedItem.TryGetComponent<Item>(out Item item))
                {
                    item.quantity = 1;
                    item.UpdateQuantityDisplay();
                }
                droppedItem.GetComponent<BounceEffect>()?.StartBounce();
            }
        }
    }
}