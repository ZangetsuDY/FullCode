using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DescriptionPanelForItems : MonoBehaviour
{
    public static DescriptionPanelForItems Instance { get; private set; }

    public GameObject descriptionPanelPrefab;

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

    public void ShowDescriptionItem(string itemName, string itemDescription, Sprite itemIcon)
    {
        GameObject newDescription = Instantiate(descriptionPanelPrefab, transform);
        newDescription.GetComponentInChildren<TMP_Text>().text = itemName;
        newDescription.transform.Find("DescriptionTXT").GetComponentInChildren<TMP_Text>().text = itemDescription;

        Image itemImage = newDescription.transform.Find("ItemImage")?.GetComponent<Image>();
        if (itemImage)
        {
            itemImage.sprite = itemIcon;
            itemImage.preserveAspect = true; 

        }
    }

    public void HideDescription()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}
