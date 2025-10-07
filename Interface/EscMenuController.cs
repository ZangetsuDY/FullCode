using UnityEngine;

public class EscMenuController : MonoBehaviour
{
    public GameObject escMenuUI;
    public GameObject profileMenuUI;
    public GameObject inventoryMenuUI;
    public GameObject GameSavedPanelUI;
    public GameObject settingsPanelUI;
    [SerializeField] public GameObject chestInventoryUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        escMenuUI.SetActive(false);
        profileMenuUI.SetActive(false);
        inventoryMenuUI.SetActive(false);
        GameSavedPanelUI.SetActive(false);
        settingsPanelUI.SetActive(false);
        chestInventoryUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if (!escMenuUI.activeSelf && PauseController.IsGamePaused)
            {
                {
                    return;
                }
            }
            DescriptionPanelForItems.Instance.HideDescription();
            escMenuUI.SetActive(!escMenuUI.activeSelf);
            profileMenuUI.SetActive(false);
            if (inventoryMenuUI.activeSelf)
            {
                InventoryController.Instance.SetInventoryOpen(false);
            }
            inventoryMenuUI.SetActive(false);
            settingsPanelUI.SetActive(false);
            PauseController.SetPause(escMenuUI.activeSelf);
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
        profileMenuUI.SetActive(!profileMenuUI.activeSelf);
        }

        if (Input.GetKeyDown(KeyCode.I))
        {
            DescriptionPanelForItems.Instance.HideDescription();
            inventoryMenuUI.SetActive(!inventoryMenuUI.activeSelf);
            InventoryController.Instance.SetInventoryOpen(inventoryMenuUI.activeSelf);
        }

    }
}
