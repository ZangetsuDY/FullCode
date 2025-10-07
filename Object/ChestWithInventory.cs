using System.Collections.Generic;
using UnityEngine;

public class ChestWithInventory : MonoBehaviour, IInteractable
{
    [Header("Main Settings")]
    public Sprite openedChestSprite;
    private Sprite _originalSprite;
    private SpriteRenderer _spriteRenderer;
    private bool _isOpened = false;
    private EscMenuController _menuController;
    public GameObject chestInventoryUIPrefab;
    public string ChestID { get; private set; }
    private bool _isInitialized = false;

    [Header("Items in Slots")]
    public SlotData[] slotsData;

    private List<GameObject> createdSlots = new List<GameObject>();

    [System.Serializable]
    public class SlotData
    {
        public GameObject itemPrefab;
        public int amountItemInSlot;
        public GameObject slotPrefab;
    }

    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _originalSprite = _spriteRenderer.sprite;

        InitializeChest();
    }

    private void InitializeChest()
    {
        if (!_isInitialized)
        {
            ChestID = GlobalHelper.GenerateUniqueID(gameObject);

            _menuController = FindFirstObjectByType<EscMenuController>();
            if (_menuController != null)
            {
                chestInventoryUIPrefab = Instantiate(_menuController.chestInventoryUI);
                chestInventoryUIPrefab.transform.SetParent(_menuController.transform, false);
                chestInventoryUIPrefab.SetActive(false);
            }

            CreateSlotsFromData();

            _isInitialized = true;
        }
    }

    public bool CanInteract()
    {
        return true;
    }

    public void Interact()
    {
        if (!_isOpened)
            OpenChest();
        else
            CloseChest();
    }

    private void OpenChest()
    {
        _spriteRenderer.sprite = openedChestSprite;
        chestInventoryUIPrefab.SetActive(true);
        _isOpened = true;
    }

    private void CloseChest()
    {
        chestInventoryUIPrefab.SetActive(false);
        _spriteRenderer.sprite = _originalSprite;
        _isOpened = false;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            CloseChest();
        }
    }

    private void CreateSlotsFromData()
    {
        foreach (Transform child in chestInventoryUIPrefab.transform)
        {
            Destroy(child.gameObject);
        }
        createdSlots.Clear();

        if (slotsData != null && slotsData.Length > 0)
        {
            for (int i = 0; i < slotsData.Length; i++)
            {
                GameObject newSlot = Instantiate(slotsData[i].slotPrefab, chestInventoryUIPrefab.transform);
                createdSlots.Add(newSlot);
            }
        }
    }

    public List<InventorySaveData> GetInventoryData()
    {
        List<InventorySaveData> inventoryData = new List<InventorySaveData>();
        for (int i = 0; i < createdSlots.Count; i++)
        {
            var slotTransform = createdSlots[i].transform;
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                inventoryData.Add(new InventorySaveData
                {
                    itemID = item.ID,
                    slotIndex = i,
                    quantity = item.quantity
                });
            }
        }
        return inventoryData;
    }

    public void LoadInventoryData(List<InventorySaveData> slotData)
    {
        if (!_isInitialized)
        {
            InitializeChest();
        }
        if (slotData == null || createdSlots.Count == 0) return;
        foreach (var slot in createdSlots)
        {
            if (slot != null)
            {
                var currentSlot = slot.GetComponent<Slot>();
                if (currentSlot != null && currentSlot.currentItem != null)
                {
                    Destroy(currentSlot.currentItem);
                    currentSlot.currentItem = null;
                }
            }
        }
        ItemBase itemBase = FindAnyObjectByType<ItemBase>();
        foreach (var savedData in slotData)
        {
            if (savedData.slotIndex < createdSlots.Count)
            {
                var slotTransform = createdSlots[savedData.slotIndex].transform;
                GameObject itemPrefab = itemBase.GetItemPrefab(savedData.itemID);
                if (itemPrefab != null)
                {
                    GameObject item = Instantiate(itemPrefab, slotTransform);
                    item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                    Item itemComponent = item.GetComponent<Item>();
                    if (itemComponent != null)
                    {
                        itemComponent.quantity = savedData.quantity;
                        itemComponent.UpdateQuantityDisplay();
                    }

                    var image = item.GetComponent<UnityEngine.UI.Image>();
                    if (image != null)
                    {
                        image.preserveAspect = true;
                    }
                    slotTransform.GetComponent<Slot>().currentItem = item;
                }
            }
        }
    }
}