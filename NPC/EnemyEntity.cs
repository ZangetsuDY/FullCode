using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EnemyEntity : MonoBehaviour
{
    public delegate void EnemyDeathHandler();
    public event EnemyDeathHandler OnEnemyDeath;
    [HideInInspector]
    public int currentHealth;
    private Animator _animator;

    [Header("Main Settings")]
    public int maxHealth;
    public GameObject hpBar;
    public GameObject currentHpBar;

    private EnemyAI _enemyAI;

    private void Start()
    {
        hpBar.SetActive(false);
        _animator = GetComponent<Animator>();
        currentHealth = maxHealth;
        _enemyAI = GetComponent<EnemyAI>();
    }
    public void TakeDamage(int damage)
    {
        _animator.SetTrigger("TakeDamageCheck");
        currentHealth -= damage;
        _enemyAI.SetAggressiveState();
        UpdateHealthBar();
        DetectDeath();
    }

    private void UpdateHealthBar()
    {
        if (hpBar != null)
        {
            float healthPercent = (float)currentHealth / maxHealth;
            if (currentHpBar != null)
            {
                currentHpBar.transform.localScale = new Vector3(healthPercent, 1, 1);
            }
        }
    }

    public bool IsDead() => currentHealth <= 0; // ћб удалить, проверить

    public void DetectDeath()
    {
        if (currentHealth <= 0)
        {
            hpBar.SetActive(false);
            _animator.SetBool("DeathCheck", true);
            DropSystem dropSystem = GetComponent<DropSystem>();
            dropSystem.DropItem(transform.position);
            OnEnemyDeath?.Invoke();
        }
    }
    // ћетоды

    public void DestroyEnemy()
    {
        Destroy(gameObject);
    }
}
