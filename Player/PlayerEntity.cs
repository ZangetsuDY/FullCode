using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEntity : MonoBehaviour
{
    [SerializeField] private int maxHealth;
    public int maxManaPool;
    private int _currentHealth;
    public int CurrentManaPool { get; set; }
    public GameObject Weapon;
    private SpriteRenderer _spriteRenderer;
    private float _defoultAlpha = 1f;
    private float _damageAlpha = 0.5f;


    [SerializeField] private PlayerStatus playerStatus;

    private void Start()
    {
        CurrentManaPool = maxManaPool;
        _currentHealth = maxHealth;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        playerStatus.UpdateHPText(_currentHealth);
        playerStatus.UpdateMPText(CurrentManaPool);

    }
    public void TakeDamage(int damage)
    {
        _currentHealth -= damage;
        playerStatus.UpdateHPText(_currentHealth);
        StartCoroutine(TakeHitColor());
        UpdateHealthBar();
        DetectDeath();
    }

    private void UpdateHealthBar()
    {
        if (playerStatus == null || playerStatus.currentHPUI == null)
        {
            Debug.Log("Check HP scripts");
            return;
        }
        float healthPercent = (float)_currentHealth / maxHealth;
        playerStatus.currentHPUI.transform.localScale = new Vector3(healthPercent, 1, 1);
    }

    public void UpdateManaBar()
    {
        Projectile projectile = FindFirstObjectByType<Projectile>();
        if (playerStatus == null || playerStatus.currentMPUI == null)
        {
            Debug.Log("Check MPUpdate scripts");
            return;
        }

        float manaPercent = (float)CurrentManaPool / maxManaPool;
        playerStatus.currentMPUI.transform.localScale = new Vector3(manaPercent, 1, 1);
        playerStatus.UpdateMPText(CurrentManaPool);
    }

    public void DetectDeath()
    {
        if (_currentHealth <= 0)
        {
            PauseController.SetPause(true);
            Debug.Log("You died");
        }
    }

    private IEnumerator TakeHitColor()
    {
        Color tempColor = _spriteRenderer.color;
        tempColor.a = _damageAlpha;
        _spriteRenderer.color = tempColor;

        yield return new WaitForSeconds(0.05f);

        tempColor.a = _defoultAlpha;
        _spriteRenderer.color = tempColor;
    }

    public void Heal(int healAmount)
    {
        _currentHealth = Mathf.Min(_currentHealth + healAmount, maxHealth);
        UpdateHealthBar();
        playerStatus.UpdateHPText(_currentHealth);
    }

    public void HealMP(int healMPAmount)
    {
        CurrentManaPool = Mathf.Min(CurrentManaPool + healMPAmount, maxManaPool);
        UpdateManaBar();

    }

    // Ìועמהû 
    public void WeaponVesualOn()
    {
        Weapon.SetActive(true);
    }

    public void WeaponVesualOff()
    {
        Weapon.SetActive(false);
    }
}
