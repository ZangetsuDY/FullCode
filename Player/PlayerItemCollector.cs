using UnityEngine;

public class PlayerItemCollector : MonoBehaviour
{
    private InventoryController inventoryController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [System.Obsolete]
    void Start()
    {
        inventoryController = FindObjectOfType<InventoryController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            Item item = collision.GetComponent<Item>();
            if (item != null && collision.gameObject.activeSelf)
            {
                bool itemAdded = inventoryController.AddItem(collision.gameObject);

                if (itemAdded)
                {
                    collision.gameObject.SetActive(false); // Деактивируем объект перед уничтожением
                    item.PickUp();
                    Destroy(collision.gameObject);
                    SoundEffectManager.Play("PickUp");
                }
            }
        }
    }
}
