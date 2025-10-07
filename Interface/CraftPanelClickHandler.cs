using UnityEngine;
using UnityEngine.EventSystems;

public class CraftPanelClickHandler : MonoBehaviour, IPointerClickHandler
{
    public CraftMenu.CraftedItemBase craftedItem;
    public CraftMenu craftMenu;
    public Transform progressLine;

    private void Start()
    {
        craftMenu = FindFirstObjectByType<CraftMenu>();
    }
    public void SetProgressLine(Transform progressLineTransform)
    {
        progressLine = progressLineTransform;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused)
        {
            return;
        }
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            craftMenu.CraftItem(craftedItem, progressLine);
        }
    }
}