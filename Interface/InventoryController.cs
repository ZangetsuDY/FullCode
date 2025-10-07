using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

public class InventoryController : MonoBehaviour
{
    private ItemBase itemBase;

    public GameObject inventoryPanel;
    public GameObject slotPrefab;
    public int slotCount;

    public static InventoryController Instance { get; private set; }
    public bool IsInventoryOpen { get; private set; }
    public void SetInventoryOpen(bool value) => IsInventoryOpen = value;
    Dictionary<int, int> itemsCountCache = new();
    public event Action OnInventoryChenged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
        Instance = this;
    }
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [System.Obsolete]
    void Start()
    {
        itemBase = FindObjectOfType<ItemBase>(); /*FindObjectOfType*/
        RebuildItemCounts();

    }

    public void RebuildItemCounts()
    {
        itemsCountCache.Clear();

        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                if (item != null)
                {
                    itemsCountCache[item.ID] = itemsCountCache.GetValueOrDefault(item.ID, 0) + item.quantity;
                }
            }
        }
        OnInventoryChenged?.Invoke();
    }

    public Dictionary<int, int> GetItemCounts()
    {
        Dictionary<int, int> totalCounts = new Dictionary<int, int>(itemsCountCache);

        HotbarController hotbar = FindFirstObjectByType<HotbarController>();
        if (hotbar != null)
        {
            Dictionary<int, int> hotbarCounts = hotbar.GetHotbarItemCounts();
            foreach (var kvp in hotbarCounts)
            {
                totalCounts[kvp.Key] = totalCounts.GetValueOrDefault(kvp.Key, 0) + kvp.Value;
            }
        }
        return totalCounts;
    }

    public bool AddItem(GameObject itemPrefab)
    {
        Item itemToAdd = itemPrefab.GetComponent<Item>();
        if (itemToAdd == null) return false;
        if (itemToAdd.notStackedItem)
        {
            return AddToEmptySlot(itemPrefab);
        }

        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem != null)
            {
                Item slotItem = slot.currentItem.GetComponent<Item>();
                if (slotItem != null && slotItem.ID == itemToAdd.ID && !slotItem.notStackedItem)
                {
                    slotItem.AddToStack(itemToAdd.quantity);
                    RebuildItemCounts();
                    return true;
                }
            }
        }
        return AddToEmptySlot(itemPrefab);
    }
    private bool AddToEmptySlot(GameObject itemPrefab)
    {
        // Поиск пустого слота в основном инвентаре
        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem == null)
            {
                GameObject newItem = Instantiate(itemPrefab, slotTransform);
                newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                Image itemImage = newItem.GetComponent<Image>();
                if (itemImage != null)
                {
                    itemImage.preserveAspect = true;
                }
                slot.currentItem = newItem;
                RebuildItemCounts();
                return true;
            }
        }
        // Если в основном инвентаре нет места - проверяем хотбар
        HotbarController hotbar = FindFirstObjectByType<HotbarController>();
        if (hotbar != null)
        {
            foreach (Transform slotTransform in hotbar.hotbarPanel.transform)
            {
                Slot slot = slotTransform.GetComponent<Slot>();
                if (slot != null && slot.currentItem == null)
                {
                    GameObject newItem = Instantiate(itemPrefab, slotTransform);
                    newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                    slot.currentItem = newItem;
                    RebuildItemCounts();
                    return true;
                }
            }
        }
        Debug.Log("Inventory is full");
        return false;
    }

    public List<InventorySaveData> GetInventoryItems()
    {
        List<InventorySaveData> invData = new List<InventorySaveData>();
        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                invData.Add(new InventorySaveData
                {
                    itemID = item.ID,
                    slotIndex = slotTransform.GetSiblingIndex(),
                    quantity = item.quantity
                });
            }
        }
        return invData;
    }

    public void SetInventoryItems(List<InventorySaveData> inventorySaveData)
    {
        foreach (Transform child in inventoryPanel.transform)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < slotCount; i++)
        {
            Instantiate(slotPrefab, inventoryPanel.transform);
        }

        foreach (InventorySaveData data in inventorySaveData)
        {
            if (data.slotIndex < slotCount)
            {
                Slot slot = inventoryPanel.transform.GetChild(data.slotIndex).GetComponent<Slot>();
                GameObject itemPrefab = itemBase.GetItemPrefab(data.itemID);
                if (itemPrefab != null)
                {
                    GameObject item = Instantiate(itemPrefab, slot.transform);
                    item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                    Image itemImage = item.GetComponent<Image>();
                    if (itemImage != null)
                    {
                        itemImage.preserveAspect = true;
                    }
                    Item itemComponent = item.GetComponent<Item>();
                    if (itemComponent != null && data.quantity > 1)
                    {
                        itemComponent.quantity = data.quantity;
                        itemComponent.UpdateQuantityDisplay();
                    }

                    slot.currentItem = item;
                }
            }
        }

        RebuildItemCounts();
    }

    public void RemoveItemsFromInventory(int itemID, int amountToRemove)
    {
        int remainingToRemove = amountToRemove;

        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            if (amountToRemove <= 0) break;

            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot?.currentItem?.GetComponent<Item>() is Item item && item.ID == itemID)
            {
                int removed = Mathf.Min(amountToRemove, item.quantity);
                item.RemoveFromStack(removed);
                amountToRemove -= removed;

                if (item.quantity == 0)
                {
                    Destroy(slot.currentItem);
                    slot.currentItem = null;
                }
            }
        }

        if (remainingToRemove > 0)
        {
            HotbarController hotbar = FindFirstObjectByType<HotbarController>();
            if (hotbar != null)
            {
                hotbar.RemoveItemsFromHotbar(itemID, remainingToRemove);
            }
        }

        RebuildItemCounts();
    }
}
