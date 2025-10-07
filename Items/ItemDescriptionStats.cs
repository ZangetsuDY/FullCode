using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDescriptionStats : MonoBehaviour
{
    public static ItemDescriptionStats Instance { get; private set; }

    public GameObject itemStatDescriptionPrefab;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetStatsOfItem(StatsItem statsItem)
    {
        GameObject newStatItem = Instantiate(itemStatDescriptionPrefab, transform);
        newStatItem.transform.Find("TXTStats").GetComponentInChildren<TMP_Text>().text = $"{statsItem.StatName}: {statsItem.Value}";

        Image ItemIconStats = newStatItem.transform.Find("IMGStats")?.GetComponent<Image>();
        if (ItemIconStats)
        {
            ItemIconStats.sprite = statsItem.IconStats;
        }
    }
}
