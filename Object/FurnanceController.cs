using System.Collections;
using System.Linq;
using UnityEngine;
public class FurnanceController : MonoBehaviour, IInteractable
{
    [Header("Furnace Settings")]
    public Sprite defaultSprite;
    public GameObject readyItemIcon;

    private bool _isCrafting;
    private bool _readyForClaim;
    private Item _currentCraftingItem;
    private Item _currentItemInTask;
    private Animator _animator;
    private float _craftingTime;

    private CraftMenu _craftMenu;
    private InventoryController _inventoryController;


    private void Start()
    {
        if (readyItemIcon != null)
        {
            readyItemIcon.SetActive(false);
        }

        GetComponent<SpriteRenderer>().sprite = defaultSprite;

        _animator = GetComponent<Animator>();
        _animator.enabled = false;

        _craftMenu = FindFirstObjectByType<CraftMenu>();
        _inventoryController = InventoryController.Instance;
    }
    public bool CanInteract()
    {
        return !_isCrafting;
    }
    public void Interact()
    {
        if (!_isCrafting && !_readyForClaim)
        {
            _craftMenu.SetFurnaceController(this);
            _craftMenu.ShowFurnaceRecipes();
            return;
        }
        if (!_isCrafting && _currentCraftingItem != null && _readyForClaim)
        {
            GiveItemToPlayer();
        }
    }
    public void StartCrafting(Item itemToCraft, int craftTime)
    {
        if (!_isCrafting && !_readyForClaim)
        {
            _isCrafting = true;
            _currentCraftingItem = itemToCraft;
            _craftingTime = craftTime;
            _animator.enabled = true;
            _currentItemInTask = itemToCraft;
            StartCoroutine(CraftingProcess());
        }
    }
    private IEnumerator CraftingProcess()
    {
        var craftedItem = _craftMenu.craftedItemBase.FirstOrDefault(x => x.SuccessfullItem.GetComponent<Item>() == _currentCraftingItem);

        if (craftedItem.NeededItemFirst != null)
        {
            _inventoryController.RemoveItemsFromInventory(
                craftedItem.NeededItemFirst.GetComponent<Item>().ID,
                craftedItem.AmountNeededItemFirst);
        }
        if (craftedItem.NeededItemSecond != null)
        {
            _inventoryController.RemoveItemsFromInventory(
                craftedItem.NeededItemSecond.GetComponent<Item>().ID,
                craftedItem.AmountNeededItemSecond);
        }
        if (craftedItem.NeededItemThird != null)
        {
            _inventoryController.RemoveItemsFromInventory(
                craftedItem.NeededItemThird.GetComponent<Item>().ID,
                craftedItem.AmountNeededItemThird);
        }
        yield return new WaitForSeconds(_craftingTime);
        _readyForClaim = true;
        _isCrafting = false;
        _animator.enabled = false;
        GetComponent<SpriteRenderer>().sprite = defaultSprite;
        ShowReadyItem();
    }
    private void GiveItemToPlayer()
    {
        if (_currentCraftingItem != null)
        {
            readyItemIcon.SetActive(false);
            _readyForClaim = false;

            InventoryController.Instance.AddItem(_currentCraftingItem.gameObject);
            _currentCraftingItem.GetComponent<Item>()?.PickUp();

            _currentCraftingItem = null;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            _craftMenu.CloseFurnanceCraftPanel();
        }
    }
    private void SetItemInIconAtInTask()
    {
        Transform needItemTransform = readyItemIcon.transform.Find("ReadyItemSlot");
        SpriteRenderer spriteRenderer = needItemTransform.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null && _currentItemInTask != null)
        {
            spriteRenderer.sprite = _currentItemInTask.gameObject.GetComponent<SpriteRenderer>().sprite;
        }
    }
    private void ShowReadyItem()
    {
        SetItemInIconAtInTask();
        if (readyItemIcon != null)
        {
            readyItemIcon.SetActive(true);
        }
    }
}