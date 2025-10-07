using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public GameObject WeaponChild;
    private Weapon _weaponComponent;
    private Animator _animator;
    private bool _canAttack = true;
    public bool IsAttacking { get; private set; }

    public float AttackCooldown = 0.5f;
    private float _lastAttackTime;
    private HotbarController _hotbarController;
    private PlayerEntity _playerEntity;
    private PlayerStatus _playerStatus;

    private int _manaCost;
    private TileManager _tileManager;


    private void Start()
    {
        WeaponChild.SetActive(false);
        _animator = GetComponent<Animator>();
        _hotbarController = FindFirstObjectByType<HotbarController>();
        _weaponComponent = WeaponChild.GetComponent<Weapon>();
        _playerEntity = FindFirstObjectByType<PlayerEntity>();
        _playerStatus = FindFirstObjectByType<PlayerStatus>();
        _tileManager = FindFirstObjectByType<TileManager>();

    }
    private void Update()
    {
        if (PauseController.IsGamePaused || _hotbarController == null)
            return;

        Transform hotbarPanelTransform = _hotbarController.hotbarPanel?.transform;
        if (hotbarPanelTransform == null)
            return;

        Slot currentSlot = GetCurrentHotbarSlot(hotbarPanelTransform);
        if (currentSlot == null || currentSlot.currentItem == null)
        {
            _tileManager?.HidePreview();
            return;
        }

        Item weaponItem = currentSlot.currentItem.GetComponent<Item>();
        if (weaponItem == null || (!weaponItem.IsWeapon && !weaponItem.IsInstrument))
        {
            _tileManager?.HidePreview();
            return;
        }

        if (weaponItem.IsInstrument && weaponItem.Hoe)
        {
            Vector3Int playerPosition = new Vector3Int(
                Mathf.RoundToInt(transform.position.x),
                Mathf.RoundToInt(transform.position.y),
                0
            );
            _tileManager?.ShowPreview(playerPosition);
        }
        else
        {
            _tileManager?.HidePreview();
        }

        _weaponComponent.SetWeaponItem(weaponItem);
        CheckForAttackInput();
    }

    private Slot GetCurrentHotbarSlot(Transform hotbarPanelTransform)
    {
        Transform slotTransform = hotbarPanelTransform.GetChild(_hotbarController.selectedSlot);
        return slotTransform?.GetComponent<Slot>();
    }
    private void CheckForAttackInput()
    {
        if (InventoryController.Instance.IsInventoryOpen) return;
        if (Mouse.current.leftButton.wasPressedThisFrame &&
            _canAttack &&
            Time.time > _lastAttackTime + AttackCooldown)
        {
            SetCurrenAnimForWeapon();
            _lastAttackTime = Time.time;
        }
        if (Mouse.current.rightButton.wasPressedThisFrame &&
            _canAttack &&
            Time.time > _lastAttackTime + AttackCooldown)
        {
            SetCurrenAnimForWeapon();
            _lastAttackTime = Time.time;
        }
    }

    private void SetCurrenAnimForWeapon()
    {
        Slot slot = _hotbarController.hotbarPanel.transform.GetChild(_hotbarController.selectedSlot).GetComponent<Slot>();
        if (slot.currentItem == null)
            return;
        Item weaponInSlot = slot.currentItem.GetComponent<Item>();
        if (weaponInSlot == null || (!weaponInSlot.IsWeapon && !weaponInSlot.IsInstrument))
        {
            Debug.Log("PlayerAttack 72 str.");
            return;
        }
        if (weaponInSlot.IsWeapon && weaponInSlot.Sword)
        {
            _animator.SetBool("Instrument", false);
            _animator.SetBool("Staff", false);
            Attack();
        }
        if (weaponInSlot.IsWeapon && weaponInSlot.Staff)
        {
            _animator.SetBool("Instrument", false);
            _animator.SetBool("Staff", true);
            IsAttacking = true;
            Attack();
        }
        if (weaponInSlot.IsInstrument && weaponInSlot.Axe)
        {
            _animator.SetBool("Instrument", true);
            _animator.SetBool("Staff", false);
            IsAttacking = true;
            Attack();
        }
        if (weaponInSlot.IsInstrument && weaponInSlot.PickAxe)
        {
            _animator.SetBool("Instrument", true);
            _animator.SetBool("Staff", false);
            IsAttacking = true;
            Attack();
        }
        if (weaponInSlot.IsInstrument && weaponInSlot.Hoe)
        {
            _animator.SetBool("Instrument", true);
            _animator.SetBool("Staff", false);
            IsAttacking = true;
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                PlowGround();
                Attack();
            }
            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                RemovePlowedGround();
                Attack();
            }
        }
    }

    private void PlowGround()
    {
        Vector3Int playerPosition = new Vector3Int(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.y),
            0
        );

        if (_tileManager != null)
        {
            _tileManager.PlowTile(playerPosition);
        }
    }

    private void RemovePlowedGround()
    {
        Vector3Int playerPosition = new Vector3Int(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.y),
            0
        );

        if (_tileManager.IsPlowedTile(playerPosition))

        {
            _tileManager.RemovePlowedTile(playerPosition);
        }

    }


    private void Attack()
    {
        Slot slot = _hotbarController.hotbarPanel.transform.GetChild(_hotbarController.selectedSlot).GetComponent<Slot>();
        if (slot.currentItem == null)
            return;
        Item weaponInSlot = slot.currentItem.GetComponent<Item>();

        float lastInputX = _animator.GetFloat("LastInputX");
        float lastInputY = _animator.GetFloat("LastInputY");
        Vector2 attackDirection = new Vector2(lastInputX, lastInputY).normalized;

        _animator.SetFloat("AttackDirectionX", lastInputX);
        _animator.SetFloat("AttackDirectionY", lastInputY);

        if (_weaponComponent != null && 
            _playerEntity.CurrentManaPool >= _manaCost &&
            Mouse.current.rightButton.wasPressedThisFrame &&
            _canAttack && !weaponInSlot.IsInstrument)
        {
            _weaponComponent.ShootProjectile(attackDirection);
            ManaCostForPool();
        }

        _animator.SetTrigger("Attack");

    }

    public void OnAttackEnd()
    {
        IsAttacking = false;
        PlayerMovment movement = GetComponent<PlayerMovment>();
        if (movement != null)
        {
            movement.RestoreLastMovement();
        }
    }

    private void ManaCostForPool()
    {
        Projectile projectile = FindFirstObjectByType<Projectile>();
        if (_playerStatus == null || _playerStatus.currentHPUI == null || projectile == null)
        {
            Debug.Log("Check MP scripts");
            return;
        }
        _manaCost = projectile.manaCost;
        if (_playerEntity.CurrentManaPool >= _manaCost)
        {
            _playerEntity.CurrentManaPool -= _manaCost;
            _playerEntity.UpdateManaBar();
        }
    }
}
