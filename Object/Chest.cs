using System.Collections;
using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{

    public bool IsOpened { get; private set; }
    public string ChestID { get; private set; }
    public GameObject itemPrefab;
    public Sprite openedSprite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChestID ??= GlobalHelper.GenerateUniqueID(gameObject);
    }

    public bool CanInteract()
    {
        return !IsOpened;
    }

    public void Interact()
    {
        if (!CanInteract()) return;
        OpenChest();
    }

    private void OpenChest()
    {
        if (IsOpened) return;
        SetOpened(true);
        SoundEffectManager.Play("OpenChest");
        if (itemPrefab)
        {
            Vector3 dropPosition = transform.position + Vector3.down;
            GameObject droppedItem = Instantiate(itemPrefab, dropPosition, itemPrefab.transform.rotation);

            if (droppedItem.TryGetComponent<Collider2D>(out var collider))
            {
                collider.enabled = false;
                StartCoroutine(EnableColliderAfterDelay(collider, 1f));
            }

            droppedItem.GetComponent<BounceEffect>()?.StartBounce();
        }
    }
    private IEnumerator EnableColliderAfterDelay(Collider2D collider, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (collider != null)
        {
            collider.enabled = true;
        }
    }

    public void SetOpened(bool opened)
    {
        if (IsOpened = opened)
        {
            GetComponent<SpriteRenderer>().sprite = openedSprite;
        }
    }

}
