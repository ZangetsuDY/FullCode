using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.U2D.Animation;

public class Weapon : MonoBehaviour
{
    private int _damageAmount;
    private BoxCollider2D _boxCollider2D;
    private Item _currentWeaponItem;
    private SpriteLibrary _spriteLibrary;

    [HideInInspector]
    public string currentSkill = "";

    [SerializeField] private WeaponSkill _weaponSkill;

    private HotbarController _hotbarController;


    private void Awake()
    {
        _boxCollider2D = GetComponent<BoxCollider2D>();
        _spriteLibrary = GetComponent<SpriteLibrary>();
        _weaponSkill = FindAnyObjectByType<WeaponSkill>();
        _hotbarController = FindFirstObjectByType<HotbarController>();
        VisualCurrentWeaponLibrary();
    }
    private void Start()
    {
        UpdateDamageAmount();
    }
    public void SetWeaponItem(Item weaponItem)
    {
        _currentWeaponItem = weaponItem;
        UpdateDamageAmount();

    }
    private void UpdateDamageAmount()
    {
        if (_currentWeaponItem != null)
        {
            var damageStats = System.Array.Find(_currentWeaponItem.statsItem, s => s.StatName == "Damage");
            if (!string.IsNullOrEmpty(damageStats.Value) && int.TryParse(damageStats.Value, out int damage))
            {
                _damageAmount = damage;
            }
        }
        else
        {
            Item weaponItem = GetComponentInParent<PlayerAttack>()?.WeaponChild?.GetComponent<Item>();
            if (weaponItem != null)
            {
                SetWeaponItem(weaponItem);
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out EnemyEntity enemyEntity) && _boxCollider2D.enabled && collision.GetType() != typeof(BoxCollider2D))
        {
            UpdateDamageAmount();
            enemyEntity.TakeDamage(_damageAmount);
        }

        Slot slot = _hotbarController.hotbarPanel.transform.GetChild(_hotbarController.selectedSlot).GetComponent<Slot>();
        if (slot == null || slot.currentItem == null)
            return;
        Item weaponInSlot = slot.currentItem.GetComponent<Item>();
        if (weaponInSlot.IsInstrument && collision.transform.TryGetComponent(out ResourcesInObject resourceInObject) && _boxCollider2D.enabled)
        {
            if (weaponInSlot.Axe)
            {
                resourceInObject.HitCheckAxe(_damageAmount);
                UpdateDamageAmount();
            }
            if (weaponInSlot.PickAxe)
            {
                if (collision.GetType() == typeof(CircleCollider2D))
                {
                    resourceInObject.HitCheckPickAxe(_damageAmount);
                    UpdateDamageAmount();
                }
            }
        }
    }
    public void VisualCurrentWeaponLibrary()
    {
        if (_hotbarController == null || _hotbarController.hotbarPanel == null ||
            _hotbarController.selectedSlot >= _hotbarController.hotbarPanel.transform.childCount)
            return;
        Slot slot = _hotbarController.hotbarPanel.transform.GetChild(_hotbarController.selectedSlot).GetComponent<Slot>();
        if (slot == null || slot.currentItem == null)
            return;
        Item weaponInSlot = slot.currentItem.GetComponent<Item>();
        if (weaponInSlot == null || (!weaponInSlot.IsWeapon && !weaponInSlot.IsInstrument))
        {
            Debug.Log("Weapon 65 str.");
            return;
        }
        if (_spriteLibrary != null && weaponInSlot.spriteLibrary != null)
        {
            _spriteLibrary.spriteLibraryAsset = weaponInSlot.spriteLibrary;
        }
    }

    public void ShootProjectile(Vector2 direction)
    {
        GameObject projectilePrefab = null;
        int damageSkillAmount = 0;
        if (!string.IsNullOrEmpty(currentSkill))
        {
            var selectedSkill = System.Array.Find(_weaponSkill.currentWeaponSkills,
               skill => skill.Name == currentSkill);
            if (selectedSkill.ProjectilePrefab != null)
            {
                projectilePrefab = selectedSkill.ProjectilePrefab;
                damageSkillAmount = selectedSkill.damageSkill;
            }
        }
        if (projectilePrefab != null)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            GameObject projectileObj = Instantiate(projectilePrefab, transform.position, Quaternion.Euler(0, 0, angle));
            Projectile projectile = projectileObj.GetComponent<Projectile>();
            if (projectile != null)
            {
                projectile.Initialize(damageSkillAmount, direction);
            }
        }
    }
}