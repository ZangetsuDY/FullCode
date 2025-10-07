using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.U2D.Animation;


[System.Serializable]
public struct StatsItem
{
    public string StatName;
    public string Value;
    public Sprite IconStats;
}


public class Item : MonoBehaviour
{
    [Header("Item Description settings")]
    public int ID;
    public string Name;
    public string description;
    public bool notStackedItem;
    public int quantity = 1;
    [Header("Rarity Settings")]
    public RarityType type;
    private Color _rarityColor;
    public Light2D rarityLight;
    public float pulseSpeed = 1f;
    public float minIntensity = 0.5f;
    public float maxIntensity = 1.5f;
    [Header("Weapon Settings")]
    public bool IsWeapon;
    public bool Staff;
    public bool Sword;
    public bool Bow;
    public SpriteLibraryAsset spriteLibrary;
    public string IntegratedSkill;
    public StatsItem[] statsItem;
    [Header("Instrument Settings")]
    public bool IsInstrument;
    public bool Axe;
    public bool PickAxe;
    public bool Hoe;
    [Header("Placement Object")]
    public bool placementItem;
    public bool farmItem;
    public RuleTile neededGroundForSet;
    public GameObject selfObject;

    private TMP_Text quantityText;
    private float _initialIntensity;

    private LightRarityColors _lightRarityColors;



    private void Start()
    {
        _lightRarityColors = FindFirstObjectByType<LightRarityColors>();
        {
            if (rarityLight == null)
            {
                rarityLight = GetComponent<Light2D>();
                if (rarityLight == null)
                {
                    rarityLight = gameObject.AddComponent<Light2D>();
                }
            }
            SetRarityColor();
            rarityLight.color = _rarityColor;
            _initialIntensity = rarityLight.intensity;
        }
    }

    private void Update()
    {
        if (rarityLight != null)
        {
            float pulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;
            rarityLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, pulse);
        }
    }

    public enum RarityType { Defoult, Rare, Epic, Legendary, Divine, Awaked }
    private void SetRarityColor()
    {
        switch (type)
        {
            case RarityType.Defoult:
                _rarityColor = _lightRarityColors.defoult;
                break;
            case RarityType.Rare:
                _rarityColor = _lightRarityColors.rare;
                break;
            case RarityType.Epic:
                _rarityColor = _lightRarityColors.epic;
                break;
            case RarityType.Legendary:
                _rarityColor = _lightRarityColors.legendary;
                break;
            case RarityType.Divine:
                _rarityColor = _lightRarityColors.divine;
                break;
            case RarityType.Awaked:
                _rarityColor = _lightRarityColors.awaked;
                break;
        }
    }

    private void Awake()
    {
        quantityText = GetComponentInChildren<TMP_Text>();
        UpdateQuantityDisplay();
    }

    public void UpdateQuantityDisplay()
    {
        if (quantityText != null)
        {
            quantityText.text = quantity > 1 ? quantity.ToString() : "";
        }
    }

    public void AddToStack(int amount = 1)
    {
        if (!notStackedItem)
        {
            quantity += amount;
            UpdateQuantityDisplay();
        }
    }

    public int RemoveFromStack(int amount = 1)
    {
        int removed = Mathf.Min(amount, quantity);
        quantity -= removed;
        UpdateQuantityDisplay();
        return removed;
    }

    public GameObject CloneItem(int newQuantity)
    {
        GameObject clone = Instantiate(gameObject);
        Item cloneItem = clone.GetComponent<Item>();
        cloneItem.quantity = newQuantity;
        cloneItem.UpdateQuantityDisplay();
        return clone;
    }

    public virtual void UseItem()
    {
        EffectItemThenUsed();
    }
    public virtual void PickUp()
    {
        Sprite itemIcon = GetComponent<SpriteRenderer>().sprite;
        if (ItemPickupUIController.Instance != null)
        {
            ItemPickupUIController.Instance.ShowItemPickup(Name, itemIcon);
        }
    }


    // Использование предметов
    public void EffectItemThenUsed()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerEntity playerEntity = player.GetComponent<PlayerEntity>();

            if (playerEntity != null)
            {
                if (ID == 8) // Зеленое желе
                {
                    ItemEffect itemEffect = FindFirstObjectByType<ItemEffect>();
                    StatsItem healingStat = statsItem.FirstOrDefault(s => s.StatName == "Heal HP");
                    if (healingStat.Value != null && int.TryParse(healingStat.Value, out int healAmount))
                    {
                        Debug.Log("Using " + Name);

                        itemEffect.HealEffect();
                        playerEntity.Heal(healAmount);
                        if (quantity > 1)
                        {
                            RemoveFromStack();
                        }
                        else
                        {
                            Destroy(gameObject);
                        }
                    }
                }
                if (ID == 3) // Стандартное зелье ХП
                {
                    ItemEffect itemEffect = FindFirstObjectByType<ItemEffect>();
                    StatsItem healingStat = statsItem.FirstOrDefault(s => s.StatName == "Heal HP");
                    if (healingStat.Value != null && int.TryParse(healingStat.Value, out int healAmount))
                    {
                        Debug.Log("Using " + Name);
                        itemEffect.HealEffect();
                        playerEntity.Heal(healAmount);

                        if (quantity > 1)
                        {
                            RemoveFromStack();
                        }
                        else
                        {
                            Destroy(gameObject);
                        }
                    }
                }
                if (ID == 2) // Стандартное зелье маны
                {
                    ItemEffect itemEffect = FindFirstObjectByType<ItemEffect>();
                    StatsItem healingMPStat = statsItem.FirstOrDefault(s => s.StatName == "Heal MP");
                    if (healingMPStat.Value != null && int.TryParse(healingMPStat.Value, out int healMPAmount))
                    {
                        Debug.Log("Using " + Name);
                        itemEffect.HealMPEffect();
                        playerEntity.HealMP(healMPAmount);

                        if (quantity > 1)
                        {
                            RemoveFromStack();
                        }
                        else
                        {
                            Destroy(gameObject);
                        }
                    }
                }
            }
        }
    }

}
