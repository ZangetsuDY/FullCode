using System.Collections;
using UnityEngine;
using static InteractionTask;

public class GrowingObject : MonoBehaviour, IInteractable
{
    [Header("Main Settings")]
    public int timeForGrowUp;
    public GameObject growUpObject;
    public RuleTile neededGround;
    public GameObject fertilizedQuestion;
    [Header("End Grow Settings")]
    public bool finalStageGrow;
    public GameObject droppedItem;
    public int amountDropItem;
    [Header("Grow Settings")]
    public int idUseItemForStartGrow;
    public bool fertilized = false;

    private bool _inGrowing;
    private bool _isPlaced;


    private void Update()
    {
        checkNeededTileForGrow();
    }
    private void Start()
    {
        if (fertilizedQuestion != null)
        {
            fertilizedQuestion.SetActive(false);
            if (!finalStageGrow)
            {
                SetItemInIconAtInTask();
            }
        }
    }

    public void Interact()
    {
        CollectFarmItem();
        UseNeededItemForStartGrow();
    }

    public bool CanInteract()
    {
        return !_inGrowing;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!_inGrowing && fertilizedQuestion != null)
        {
            if (collision.GetType() == typeof(CircleCollider2D))
            {
                fertilizedQuestion.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!_inGrowing && fertilizedQuestion != null)
        {
            if (collision.GetType() == typeof(CircleCollider2D))
            {
                fertilizedQuestion.SetActive(false);
            }
        }
    }

    private IEnumerator TimerGrowUp()
    {
        yield return new WaitForSeconds(timeForGrowUp);
        Destroy(gameObject);
        SetGrowUpObject();
    }

    private void SetGrowUpObject()
    {
        GameObject newObject = Instantiate(growUpObject, transform.position, Quaternion.identity);
        GrowingObject grownObjectComponent = newObject.GetComponent<GrowingObject>();
        if (grownObjectComponent != null)
        {
            grownObjectComponent.neededGround = neededGround;
            grownObjectComponent.OnPlaced();
        }
    }

    private bool UseNeededItemForStartGrow()
    {
        Transform fertilizedEffect = transform.Find("Fertilized");
        HotbarController hotbarController = FindFirstObjectByType<HotbarController>();
        Slot slot = hotbarController.hotbarPanel.transform.GetChild(hotbarController.selectedSlot).GetComponent<Slot>();
        if (slot.currentItem == null)
            return false;
        Item requiredItem = slot.currentItem.GetComponent<Item>();
        if (requiredItem != null && requiredItem.ID == idUseItemForStartGrow && !fertilized && !finalStageGrow)
        {
            StartCoroutine(TimerGrowUp());
            _inGrowing = true;
            if (requiredItem.quantity > 1)
            {
                requiredItem.RemoveFromStack();
            }
            else
            {
                Destroy(requiredItem.gameObject);
            }
            fertilizedEffect.gameObject.SetActive(true);
            fertilizedQuestion.SetActive(false);
            fertilized = true;
        }
        return false;
    }

    public void checkNeededTileForGrow()
    {
        if (!_isPlaced) return;

        TileManager tileManager = FindFirstObjectByType<TileManager>();
        Vector3Int tilePosition = new Vector3Int(
            Mathf.FloorToInt(transform.position.x),
            Mathf.FloorToInt(transform.position.y),
            0
        );
        if (neededGround != null && tileManager.GetTile(tilePosition) != neededGround)
        {
            Destroy(gameObject);
        }
    }
    public void OnPlaced()
    {
        _isPlaced = true;
        checkNeededTileForGrow();
    }
    private void SetItemInIconAtInTask()
    {
        if (finalStageGrow) return;
        Transform needItemTransform = fertilizedQuestion.transform.Find("NeededItem");
        SpriteRenderer spriteRenderer = needItemTransform.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            ItemBase itemBase = FindFirstObjectByType<ItemBase>();
            if (itemBase != null)
            {
                GameObject itemPrefab = itemBase.GetItemPrefab(idUseItemForStartGrow);
                if (itemPrefab != null)
                {
                    spriteRenderer.sprite = itemPrefab.GetComponent<SpriteRenderer>().sprite;
                }
            }
        }
    }
    public void CollectFarmItem()
    {
        if (finalStageGrow)
        {
            DropSystem dropSystem = GetComponent<DropSystem>();
            dropSystem.DropItem(transform.position);
            Destroy(gameObject);
        }
        return;
    }
    public void DeletGrowObject()
    {
        Destroy(gameObject);
    }
}
