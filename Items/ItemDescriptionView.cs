using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemDescriptionView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!InventoryController.Instance.IsInventoryOpen)
        {
            DescriptionPanelForItems.Instance.HideDescription();
            return;
        }
        Item item = GetComponent<Item>();
        if (item != null)
        {
            DescriptionPanelForItems.Instance.ShowDescriptionItem(item.Name, item.description, item.GetComponent<Image>().sprite);
            if (ItemDescriptionStats.Instance != null)
            {
                foreach (var stat in item.statsItem)
                {
                    ItemDescriptionStats.Instance.SetStatsOfItem(stat);
                }
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        DescriptionPanelForItems.Instance.HideDescription();
    }
}
