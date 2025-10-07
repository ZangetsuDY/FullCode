using System.Collections.Specialized;
using UnityEngine;
using UnityEngine.InputSystem;


public class InteractionTask : MonoBehaviour, IInteractable
{
    private IInteractable interactableInRange = null;
    public GameObject interactionIcon;
    public GameObject interactionVFXPrefab;
    public TaskType type;
    public int UseItemID;
    public GameObject ObjectAfterInteract;

    public enum TaskType { NeededItem, DefeatEnemy, DestroyBlock, UseItem }

    private HotbarController _hotbarController;


    public void Interact()
    {
        if (!CanInteract()) return;
        UseNeededItem();
    }

    public bool CanInteract()
    {
        return type == TaskType.UseItem;
    }

    private void Awake()
    {
        _hotbarController = FindFirstObjectByType<HotbarController>();
    }

    private void Start()
    {
        interactionIcon.SetActive(false);
        SetItemInIconAtInTask();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed && interactableInRange != null)
        {
            interactableInRange?.Interact();
            if (!interactableInRange.CanInteract())
            {
                interactionIcon.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetType() != typeof(CircleCollider2D))
        {
            interactionIcon.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetType() != typeof(CircleCollider2D))
        {
            interactionIcon.SetActive(false);
        }
    }

    private void SetItemInIconAtInTask()
    {
        if (type == TaskType.UseItem)
        {
            Transform needItemTransform = interactionIcon.transform.Find("NeededItem");
            SpriteRenderer spriteRenderer = needItemTransform.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                ItemBase itemBase = FindFirstObjectByType<ItemBase>();
                if (itemBase != null)
                {
                    GameObject itemPrefab = itemBase.GetItemPrefab(UseItemID);
                    if (itemPrefab != null)
                    {
                        spriteRenderer.sprite = itemPrefab.GetComponent<SpriteRenderer>().sprite;
                    }
                }
            }
        }
    }

    private bool UseNeededItem()
    {
        if (type == TaskType.UseItem)
        {
            Slot slot = _hotbarController.hotbarPanel.transform.GetChild(_hotbarController.selectedSlot).GetComponent<Slot>();
            if (slot.currentItem == null)
                return false;
            Item requiredItem = slot.currentItem.GetComponent<Item>();
            if (requiredItem != null && requiredItem.ID == UseItemID)
            {
                ParticlePlay();
                interactionIcon.SetActive(false);
                GameObject newObject = Instantiate(ObjectAfterInteract, transform.position, Quaternion.identity);
                Destroy(gameObject);
                return true;
            }
        }
        return false;
    }

    private void ParticlePlay()
    {
        if (interactionVFXPrefab != null)
        {
            Instantiate(interactionVFXPrefab, transform.position, Quaternion.identity);
        }
    }
}
