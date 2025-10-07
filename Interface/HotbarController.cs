using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HotbarController : MonoBehaviour
{
    public GameObject hotbarPanel;
    public GameObject slotPrefab;
    public GameObject WeaponHandle;
    public int slotCount = 8;
    public Color selectedSlotColorNewSecond = new Color(0.051f, 1f, 0f, 1f);
    public Color defaultSlotColorNew = new Color(0.86f, 0.86f, 0.86f, 0.92f);
    public int selectedSlot = 20;
    private int previousSelectedSlot = -1;

    private ItemBase itemBase;
    private Weapon _weapon;

    private Key[] hotbarKeys;


    [System.Obsolete]
    private void Awake()
    {
        itemBase = FindObjectOfType<ItemBase>();

        hotbarKeys = new Key[slotCount];
        for (int i = 0; i < slotCount; i++)
        {
            hotbarKeys[i] = i < 9 ? (Key)((int)Key.Digit1 + i) : Key.Digit0;
        }
        
    }

    private void Start()
    {
        _weapon = WeaponHandle.GetComponent<Weapon>();
    }

    void Update()
    {
        for (int i = 0; i < slotCount; i++)
        {
            if (Keyboard.current[hotbarKeys[i]].wasPressedThisFrame)
            {
                SelectSlot(i);
            }
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            UseSelectedItem();
        }
    }
    private void SelectSlot(int index)
    {
        previousSelectedSlot = selectedSlot;
        selectedSlot = index;
        UpdateSlotTransparency();
        WeaponLibraryThenSelectedSlot();
        ShowSelectedItemSkill();
    }

    private void WeaponLibraryThenSelectedSlot()
    {
        Slot slot = hotbarPanel.transform.GetChild(selectedSlot).GetComponent<Slot>();
        if (slot.currentItem == null)
            return;
        Item weaponInSlot = slot.currentItem.GetComponent<Item>();
    
        if (weaponInSlot == null || (!weaponInSlot.IsWeapon && !weaponInSlot.IsInstrument))
        {
            return;
        }
        if (weaponInSlot.IsWeapon)
        {
            _weapon.VisualCurrentWeaponLibrary();
        }
        if (weaponInSlot.IsInstrument)
        {
            _weapon.VisualCurrentWeaponLibrary();
        }

    }
    private void UseSelectedItem()
    {
        Slot slot = hotbarPanel.transform.GetChild(selectedSlot).GetComponent<Slot>();
        if (slot.currentItem != null)
        {
            Item item = slot.currentItem.GetComponent<Item>();
            item.UseItem();
        }
    }

    private void UpdateSlotTransparency()
    {
        if (previousSelectedSlot >= 0 && previousSelectedSlot < hotbarPanel.transform.childCount)
        {
            Transform previousSlot = hotbarPanel.transform.GetChild(previousSelectedSlot);
            UnityEngine.UI.Image previousImage = previousSlot.GetComponent<UnityEngine.UI.Image>();
            if (previousImage != null)
            {
                previousImage.color = defaultSlotColorNew;
            }
        }
        if (selectedSlot >= 0 && selectedSlot < hotbarPanel.transform.childCount)
        {
            Transform currentSlot = hotbarPanel.transform.GetChild(selectedSlot);
            UnityEngine.UI.Image currentImage = currentSlot.GetComponent<UnityEngine.UI.Image>();
            if (currentImage != null)
            {
                currentImage.color = selectedSlotColorNewSecond;
            }
        }
    }

    public List<InventorySaveData> GetHotbarItems()
    {
        List<InventorySaveData> hotBarData = new List<InventorySaveData>();
        foreach (Transform slotTransform in hotbarPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                hotBarData.Add(new InventorySaveData
                {
                    itemID = item.ID,
                    slotIndex = slotTransform.GetSiblingIndex(),
                    quantity = item.quantity
                });
            }
        }
        return hotBarData;
    }

    public void SetHotbarItems(List<InventorySaveData> inventorySaveData)
    {
        foreach (Transform child in hotbarPanel.transform)
        {
            Destroy(child.gameObject);
        }
        for (int i = 0; i < slotCount; i++)
        {
            Instantiate(slotPrefab, hotbarPanel.transform);
        }
        foreach (InventorySaveData data in inventorySaveData)
        {
            if (data.slotIndex < slotCount)
            {
                Slot slot = hotbarPanel.transform.GetChild(data.slotIndex).GetComponent<Slot>();
                GameObject itemPrefab = itemBase.GetItemPrefab(data.itemID);
                if (itemPrefab != null)
                {
                    GameObject item = Instantiate(itemPrefab, slot.transform);
                    item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                    Image itemImage = item.GetComponent<Image>();   // *
                    if (itemImage != null)
                    {
                        itemImage.preserveAspect = true;
                    }                                               // *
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
    }

    public Dictionary<int, int> GetHotbarItemCounts()
    {
        Dictionary<int, int> itemsCountCache = new Dictionary<int, int>();
        foreach (Transform slotTransform in hotbarPanel.transform)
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

        return itemsCountCache;
    }

    public void RemoveItemsFromHotbar(int itemID, int amountToRemove)
    {
        foreach (Transform slotTransform in hotbarPanel.transform)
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
    }

    public void ShowSelectedItemSkill()
    {
        if (hotbarPanel == null) return;

        Slot currentSlot = hotbarPanel.transform.GetChild(selectedSlot).GetComponent<Slot>();
        if (currentSlot?.currentItem == null)
        {
            _weapon.currentSkill = "";
            return;
        }
        Item selectedItem = currentSlot.currentItem.GetComponent<Item>();
        if (selectedItem != null)
        {
            _weapon.currentSkill = selectedItem.IntegratedSkill;
        }
    }
}
