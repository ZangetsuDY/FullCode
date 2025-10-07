using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CraftMenu : MonoBehaviour
{
    [System.Serializable]
    public struct CraftedItemBase
    {
        [Header("Main Item")]
        public string Name;
        public GameObject SuccessfullItem;
        public int CraftTime;
        public CraftType CheckTable;
        [Header("First Item")]
        public GameObject NeededItemFirst;
        public int AmountNeededItemFirst;
        [Header("Second Item")]
        public GameObject NeededItemSecond;
        public int AmountNeededItemSecond;
        [Header("Third Item")]
        public GameObject NeededItemThird;
        public int AmountNeededItemThird;
    }

    [Header("Object Settings")]
    public GameObject CraftListContent;
    public GameObject CraftPanel;
    public GameObject IngredientItemSlot;
    public GameObject CraftPanelUI;
    [Header("Crafted Item Base")]
    public CraftedItemBase[] craftedItemBase;

    private InventoryController _inventoryController;
    private FurnanceController _furnanceController;
    private Transform _progressLine;
    private bool _canCraft = true;
    private bool _madeItem = false;
    private bool _canUpdate = true;

    public enum CraftType { WithOutTable, CraftTabelDefoult, CraftTableModern, CraftTableSmith, DefoultFurnance }

    private void Start()
    {
        CreateCraftPanels();
        _inventoryController = InventoryController.Instance;
    }

    private void Update()
    {
        UpdateCraftPanels();
    }

    public void CraftItem(CraftedItemBase craftedItem, Transform progressLine)
    {
        _progressLine = progressLine;

        if (craftedItem.NeededItemFirst != null)
        {
            int availableAmount = CheckItemForAmountIngredient(craftedItem.NeededItemFirst);
            if (availableAmount < craftedItem.AmountNeededItemFirst)
            {
                _canCraft = false;
            }
        }
        if (craftedItem.NeededItemSecond != null)
        {
            int availableAmount = CheckItemForAmountIngredient(craftedItem.NeededItemSecond);
            if (availableAmount < craftedItem.AmountNeededItemSecond)
            {
                _canCraft = false;
            }
        }
        if (craftedItem.NeededItemThird != null)
        {
            int availableAmount = CheckItemForAmountIngredient(craftedItem.NeededItemThird);
            if (availableAmount < craftedItem.AmountNeededItemThird)
            {
                _canCraft = false;
            }
        }
        if (_canCraft)
        {
            if (craftedItem.CheckTable == CraftType.DefoultFurnance && _furnanceController != null)
            {
                _furnanceController.StartCrafting(craftedItem.SuccessfullItem.GetComponent<Item>(), craftedItem.CraftTime);
                CloseFurnanceCraftPanel();
            }
            else
            {
                StartCoroutine(CraftItemWithProgress(craftedItem));
            }
        }

    }

    private IEnumerator CraftItemWithProgress(CraftedItemBase craftedItem)
    {
        _canCraft = false;
        if (craftedItem.NeededItemFirst != null)
        {
            _inventoryController.RemoveItemsFromInventory(craftedItem.NeededItemFirst.GetComponent<Item>().ID,
            craftedItem.AmountNeededItemFirst);
        }
        if (craftedItem.NeededItemSecond != null)
        {
            _inventoryController.RemoveItemsFromInventory(craftedItem.NeededItemSecond.GetComponent<Item>().ID,
            craftedItem.AmountNeededItemSecond);
        }
        if (craftedItem.NeededItemThird != null)
        {
            _inventoryController.RemoveItemsFromInventory(craftedItem.NeededItemThird.GetComponent<Item>().ID,
             craftedItem.AmountNeededItemThird);
        }
        if (_progressLine != null)
        {
            StartCoroutine(ManageProgressLine(_progressLine, craftedItem.CraftTime));

            yield return new WaitUntil(() => _madeItem);

            _inventoryController.AddItem(craftedItem.SuccessfullItem);
            craftedItem.SuccessfullItem.GetComponent<Item>()?.PickUp();
            _madeItem = false;
            _canCraft = true;
        }
    }

    private void CreateCraftPanels()
    {
        foreach (Transform child in CraftListContent.transform)
        {
            Destroy(child.gameObject);
        }
        foreach (CraftedItemBase craftedItem in craftedItemBase)
        {
            GameObject newPanel = Instantiate(CraftPanel, CraftListContent.transform);
            var clickHandler = newPanel.GetComponent<CraftPanelClickHandler>();
            if (clickHandler == null)
            {
                clickHandler = newPanel.AddComponent<CraftPanelClickHandler>();
            }
            clickHandler.craftedItem = craftedItem;
            clickHandler.craftMenu = this;
            Transform progressLineTransform = newPanel.transform.Find("ProgressLine");
            if (progressLineTransform != null)
            {
                clickHandler.SetProgressLine(progressLineTransform);
            }
            else
            {
                Debug.LogError("ProgressLine не найден в новой панели");
            }

            Transform mainItemSlot = newPanel.transform.Find("CraftedItemImage");
            Transform ingredientsParent = newPanel.transform.Find("NeededItemForCraft");
            if (mainItemSlot != null)
            {
                GameObject mainItem = Instantiate(craftedItem.SuccessfullItem, mainItemSlot);
                mainItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                Destroy(mainItem.GetComponent<ItemDragHandler>());
            }
            if (ingredientsParent != null)
            {
                if (craftedItem.NeededItemFirst != null)
                {
                    GameObject ingredient1 = Instantiate(IngredientItemSlot, ingredientsParent);
                    SetupIngredient(ingredient1, craftedItem.NeededItemFirst, craftedItem.AmountNeededItemFirst);
                }

                if (craftedItem.NeededItemSecond != null)
                {
                    GameObject ingredient2 = Instantiate(IngredientItemSlot, ingredientsParent);
                    SetupIngredient(ingredient2, craftedItem.NeededItemSecond, craftedItem.AmountNeededItemSecond);
                }
                if (craftedItem.NeededItemThird != null)
                {
                    GameObject ingredient3 = Instantiate(IngredientItemSlot, ingredientsParent);
                    SetupIngredient(ingredient3, craftedItem.NeededItemThird, craftedItem.AmountNeededItemThird);
                }
            }
        }
    }

    private IEnumerator ManageProgressLine(Transform progressLine, float craftTime)
    {
        RectTransform rectTransform = progressLine.GetComponent<RectTransform>();
        float startWidth = 0f;
        float targetWidth = 180f;
        float elapsed = 0f;

        while (elapsed < craftTime)
        {
            if (!PauseController.IsGamePaused)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / craftTime);
                float currentWidth = Mathf.Lerp(startWidth, targetWidth, progress);
                rectTransform.sizeDelta = new Vector2(currentWidth, rectTransform.sizeDelta.y);
            }
            yield return null;
        }
        _madeItem = true;
        rectTransform.sizeDelta = new Vector2(0, rectTransform.sizeDelta.y);
    }

    private void SetupIngredient(GameObject ingredientObject, GameObject itemPrefab, int amount)
    {
        if (ingredientObject == null)
        {
            Debug.LogWarning("ingredientObject is null");
            return;
        }
        if (itemPrefab == null)
        {
            Debug.LogWarning("itemPrefab is null");
            return;
        }
        GameObject ingredientItem = Instantiate(itemPrefab, ingredientObject.transform);
        int availableAmount = CheckItemForAmountIngredient(itemPrefab);
        RectTransform rt = ingredientItem.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(40f, 40f);
        if (ingredientItem != null)
        {
            Image image = ingredientItem.GetComponent<Image>();
            image.preserveAspect = true;
            image.rectTransform.anchoredPosition = Vector2.zero;

            // Затемняем изображение если недостаточно предметов
            Color color = image.color;
            color.a = availableAmount >= amount ? 1f : 0.5f;
            image.color = color;

            Destroy(ingredientItem.GetComponent<ItemDragHandler>());
        }
        Transform amountIngredient = ingredientObject.transform.Find("AmountIngredient");
        if (amountIngredient != null)
        {
            TMPro.TextMeshProUGUI amountText = amountIngredient.GetComponent<TMPro.TextMeshProUGUI>();
            if (amountText != null)
            {
                string text = $"{amount}";
                amountText.text = text;
                amountText.color = availableAmount >= amount ? Color.white : Color.red;
            }
        }
    }

    private int CheckItemForAmountIngredient(GameObject itemPrefab)
    {
        int availableAmount = 0;
        if (_inventoryController != null)
        {
            Dictionary<int, int> itemCounts = _inventoryController.GetItemCounts();
            Item itemComponent = itemPrefab.GetComponent<Item>();
            if (itemComponent != null)
            {
                availableAmount = itemCounts.GetValueOrDefault(itemComponent.ID, 0);
            }
        }
        return availableAmount;
    }

    private void UpdateCraftPanels()
    {
        if (!_canUpdate) return;
        Collider2D[] colliders = Physics2D.OverlapCircleAll
            (GameObject.FindGameObjectWithTag("Player").transform.position, 1f);
        bool hasDefoultTable = false;
        //bool hasDefoultFurnace = false;
        foreach (Collider2D collider in colliders)
        {
            if (collider.TryGetComponent<CraftTableController>(out var table))
            {
                if (table.defoultCraftTable)
                {
                    hasDefoultTable = true;
                    break; // Удали коменты чтобы добавить новый стол вместе
                }
                /*if (table.defoultFurnace)
                {
                    hasDefoultFurnace = true;
                }*/
            }
        }
        foreach (Transform child in CraftListContent.transform)
        {
            Transform ingredientsParent = child.Find("NeededItemForCraft");

            CraftPanelClickHandler craftPanel = child.GetComponent<CraftPanelClickHandler>();
            bool checkTypeTableNear = craftPanel.craftedItem.CheckTable == CraftType.WithOutTable ||
                         (craftPanel.craftedItem.CheckTable == CraftType.CraftTabelDefoult && hasDefoultTable/* ||
            craftPanel.craftedItem.CheckTable == CraftType.DefoultFurnance && hasDefoultFurnace*/);
            child.gameObject.SetActive(checkTypeTableNear);

            if (checkTypeTableNear && ingredientsParent != null)
            {
                foreach (Transform ingredientSlot in ingredientsParent)
                {
                    GameObject currentItem = ingredientSlot.GetComponentInChildren<Item>()?.gameObject;
                    if (currentItem != null)
                    {
                        int amount = int.Parse(ingredientSlot.Find("AmountIngredient")?.GetComponent<TMPro.TextMeshProUGUI>()?.text ?? "0");
                        int availableAmount = CheckItemForAmountIngredient(currentItem);

                        Image image = currentItem.GetComponent<Image>();
                        if (image != null)
                        {
                            Color color = image.color;
                            color.a = availableAmount >= amount ? 1f : 0.5f;
                            image.color = color;
                        }
                        TMPro.TextMeshProUGUI amountText = ingredientSlot.Find("AmountIngredient")?.GetComponent<TMPro.TextMeshProUGUI>();
                        if (amountText != null)
                        {
                            amountText.color = availableAmount >= amount ? Color.white : Color.red;
                        }
                    }
                }
            }
        }
    }
    public void SetFurnaceController(FurnanceController furnaceController)
    {
        _furnanceController = furnaceController;
    }
    public void ShowFurnaceRecipes()
    {
        foreach (Transform child in CraftListContent.transform)
        {
            child.gameObject.SetActive(false);
        }
        _canUpdate = false;
        CreateFurnaceRecipePanel();
        CraftPanelUI.SetActive(true);
    }

    public void CreateFurnaceRecipePanel()
    {
        foreach (CraftedItemBase craftedItem in craftedItemBase)
        {
            if (craftedItem.CheckTable == CraftType.DefoultFurnance)
            {
                GameObject newPanel = Instantiate(CraftPanel, CraftListContent.transform);
                var clickHandler = newPanel.GetComponent<CraftPanelClickHandler>();
                if (clickHandler == null)
                {
                    clickHandler = newPanel.AddComponent<CraftPanelClickHandler>();
                }
                clickHandler.craftedItem = craftedItem;
                clickHandler.craftMenu = this;
                Transform progressLineTransform = newPanel.transform.Find("ProgressLine");
                if (progressLineTransform != null)
                {
                    clickHandler.SetProgressLine(progressLineTransform);
                }
                Transform mainItemSlot = newPanel.transform.Find("CraftedItemImage");
                Transform ingredientsParent = newPanel.transform.Find("NeededItemForCraft");
                if (mainItemSlot != null)
                {
                    GameObject mainItem = Instantiate(craftedItem.SuccessfullItem, mainItemSlot);
                    mainItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                    Destroy(mainItem.GetComponent<ItemDragHandler>());
                }
                if (ingredientsParent != null)
                {
                    if (craftedItem.NeededItemFirst != null)
                    {
                        GameObject ingredient1 = Instantiate(IngredientItemSlot, ingredientsParent);
                        SetupIngredient(ingredient1, craftedItem.NeededItemFirst, craftedItem.AmountNeededItemFirst);
                    }
                    if (craftedItem.NeededItemSecond != null)
                    {
                        GameObject ingredient2 = Instantiate(IngredientItemSlot, ingredientsParent);
                        SetupIngredient(ingredient2, craftedItem.NeededItemSecond, craftedItem.AmountNeededItemSecond);
                    }
                    if (craftedItem.NeededItemThird != null)
                    {
                        GameObject ingredient3 = Instantiate(IngredientItemSlot, ingredientsParent);
                        SetupIngredient(ingredient3, craftedItem.NeededItemThird, craftedItem.AmountNeededItemThird);
                    }
                }
            }
        }
    }
    public void CloseFurnanceCraftPanel()
    {
        CraftPanelUI.SetActive(false);
        _canUpdate = true;
    }
}
