using MainGame.Utils;
using System;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("State for Enemy")]
    [SerializeField] private State startingState;
    [SerializeField] private float roamingDistanceMax = 7f;
    [SerializeField] private float roamingDistanceMin = 3f;
    [SerializeField] private float roamingTimerMax = 15f;

    [Header("Chasing Settings")]
    [SerializeField] private bool isChasingEnemy = false;
    [SerializeField] private float chasingDistance = 4f;
    [SerializeField] private float aggressiveChaseDistance = 10f;
    [SerializeField] private float chasingSpeedMultiplayer = 2f;
    private Transform _playerTransform;

    [Header("Attack Settings")]
    [SerializeField] private bool isAttackingEnemy = false;
    private bool isAggressiveAfterDamage = true;
    [SerializeField] private int damageAmount = 2;
    [SerializeField] private float attackingDistance = 1f;
    [SerializeField] private float attackRate = 1f;
    private float _nextAttackTime = 0f;
    private BoxCollider2D _boxCollider2D;

    [Header("Boss Settings")]
    [SerializeField] private bool isBoss;

    [Header("AoE Skill")]
    [SerializeField] private bool hasAoeSkill;
    public string nameAoeSkill;
    public int usingAoeCooldown;
    [Range(0, 100)]
    public float currentHpToUseAoe;

    [Header("Target Skill")]
    [SerializeField] private bool hasTargetSkills;
    public string nameTargetSkill;
    public int usingTargetCooldown;
    [Range(0, 100)]
    public float currentHpToUseTarget;

    [Header("Rage Skill")]
    [SerializeField] private bool hasRageSkills;
    public string nameRageSkill;
    public int usingRageCooldown;
    [Range(0, 100)]
    public float currentHpToUseRage;

    private NavMeshAgent _navMeshAgent;
    private State _currentState;
    private float _roamingTimer;

    private Animator _animator;
    private Vector3 _roamingPosition;
    private Vector3 _startingPosition;

    private float _roamingSpped;
    private float _chasingSpeed;

    public event EventHandler OnEnemyAttack;

    private EnemyEntity _enemyEntity;

    private float _lastInputX;
    private float _lastInputY;
    private float _lastSpecialAttackTime;

    private enum State
    {
        Idle,
        Roaming,
        Chasing,
        Attacking,
        UseSkill,
        Death
    }

    private void Start() // Удалить весь Start для прожения по все карте
    {
        _startingPosition = transform.position;
    }

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _navMeshAgent.updateRotation = false;
        _navMeshAgent.updateUpAxis = false;
        _currentState = startingState;

        _roamingSpped = _navMeshAgent.speed;
        _chasingSpeed = _navMeshAgent.speed * chasingSpeedMultiplayer;

        _boxCollider2D = GetComponent<BoxCollider2D>();

        _enemyEntity = GetComponent<EnemyEntity>();

        _playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        StateHandler();
    }

    private void StateHandler()
    {
        if (PauseController.IsGamePaused)
        {
            _animator.SetBool("isWalking", false);
            _animator.SetFloat("LastInputX", _lastInputX);
            _animator.SetFloat("LastInputY", _lastInputY);
            _navMeshAgent.isStopped = true;
            return;
        }
        else
        {
            //_navMeshAgent.isStopped = false;
            switch (_currentState)
            {
                default:
                case State.Idle:
                    break;

                case State.Roaming:
                    _enemyEntity.hpBar.SetActive(false);
                    _roamingTimer -= Time.deltaTime;
                    if (_roamingTimer < 0)
                    {
                        Roaming();
                        _roamingTimer = roamingTimerMax;
                    }
                    UpdateMovement();
                    CheckCurrentState();
                    break;
                case State.UseSkill:
                    UseAoESkill();
                    CheckCurrentState();
                    break;
                case State.Chasing:
                    _enemyEntity.hpBar.SetActive(false);
                    ChasingTarget();
                    UpdateMovement();
                    CheckCurrentState();
                    break;
                case State.Attacking:
                    _enemyEntity.hpBar.SetActive(true);
                    AttackingTarget();
                    CheckCurrentState();
                    break;
                case State.Death:
                    _enemyEntity.hpBar.SetActive(false);
                    break;

            }
        }
    }

    private void ChasingTarget()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, _playerTransform.position);
        if (distanceToPlayer <= attackingDistance)
        {
            _navMeshAgent.ResetPath();
            _currentState = State.Attacking;
        }
        else
        {
            _navMeshAgent.SetDestination(_playerTransform.position);
        }
    }

    private void CheckCurrentState()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, _playerTransform.position);
        if (_enemyEntity.IsDead())
        {
            _currentState = State.Death;
            return;
        }
        State newState = State.Roaming;
        if (isBoss && hasAoeSkill && distanceToPlayer <= chasingDistance &&
            Time.time > _lastSpecialAttackTime + usingAoeCooldown)
        {
            EnemyEntity enemyEntity = GetComponent<EnemyEntity>();
            if (enemyEntity != null)
            {
                float currentHpPercent = ((float)enemyEntity.currentHealth / enemyEntity.maxHealth) * 100f;
                if (currentHpPercent <= currentHpToUseAoe)
                {
                    newState = State.UseSkill;
                }
            }
        }
        if (newState != State.UseSkill)
        {
            if (isChasingEnemy)
            {
                if (distanceToPlayer <= chasingDistance)
                {
                    newState = State.Chasing;
                }
            }
            if (isAttackingEnemy)
            {
                if (distanceToPlayer <= attackingDistance)
                {
                    newState = State.Attacking;
                }
            }
        }
        if (newState != _currentState)
        {
            if (newState == State.Chasing)
            {
                _navMeshAgent.ResetPath();
                _navMeshAgent.speed = _chasingSpeed;
            }
            else if (newState == State.Roaming)
            {
                _roamingTimer = 0f;
                _navMeshAgent.speed = _roamingSpped;
            }
            else if (newState == State.Attacking)
            {
                _navMeshAgent.ResetPath();
            }
            else if (newState == State.UseSkill)
            {
                _navMeshAgent.ResetPath();
            }
            _currentState = newState;
        }
    }

    public void SetAggressiveState()
    {
        if (isAggressiveAfterDamage)
        {
            isChasingEnemy = true;
            chasingDistance = aggressiveChaseDistance;
            _currentState = State.Chasing;
            _navMeshAgent.speed = _chasingSpeed;
        }
    }

    private void AttackingTarget()
    {
        if (Time.time > _nextAttackTime)
        {
            // Обычная атака
            Vector2 direction = (_playerTransform.position - transform.position).normalized;
            _lastInputX = direction.x;
            _lastInputY = direction.y;

            OnEnemyAttack?.Invoke(this, EventArgs.Empty);
            Attack();

            Vector2 directionToPlayer = (_playerTransform.position - transform.position).normalized;
            _lastInputX = directionToPlayer.x;
            _lastInputY = directionToPlayer.y;
            _animator.SetFloat("LastInputX", _lastInputX);
            _animator.SetFloat("LastInputY", _lastInputY);

            float distanceToPlayer = Vector3.Distance(transform.position, _playerTransform.position);
            if (distanceToPlayer > attackingDistance)
            {
                _currentState = State.Chasing;
                ChasingTarget();
            }
            _nextAttackTime = Time.time + attackRate;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_currentState == State.Attacking && _boxCollider2D.enabled)
        {
            if (collision.transform.TryGetComponent(out PlayerEntity playerEntity) && collision.GetType() == typeof(BoxCollider2D))
            {
                playerEntity.TakeDamage(damageAmount);

            }
        }
    }

    private void Attack()
    {
        float lastInputX = _animator.GetFloat("LastInputX");
        float lastInputY = _animator.GetFloat("LastInputY");
        // Направление атаки
        _animator.SetFloat("AttackDirectionX", lastInputX);
        _animator.SetFloat("AttackDirectionY", lastInputY);
        _animator.SetBool("isWalking", false);

        _animator.SetTrigger("Attack");
    }

    private void Roaming()
    {
        // StartingPosition = transform.position; Чтобы ходил не только по привязанной точке, а по все карте
        _roamingPosition = GetRoamingPosition();
        _navMeshAgent.SetDestination(_roamingPosition);
    }

    private Vector3 GetRoamingPosition()
    {
        return _startingPosition + Utils.GetRandomDir() * UnityEngine.Random.Range(roamingDistanceMin, roamingDistanceMax);
    }

    private void UpdateMovement()
    {
        Vector2 movement = _navMeshAgent.velocity;
        if (movement.magnitude > 0.1f)
        {
            _lastInputX = movement.normalized.x;
            _lastInputY = movement.normalized.y;
            _animator.SetFloat("InputX", _lastInputX);
            _animator.SetFloat("InputY", _lastInputY);
            _animator.SetBool("isWalking", true);
        }
        else
        {
            _animator.SetBool("isWalking", false);
        }
        _animator.SetFloat("LastInputX", _lastInputX);
        _animator.SetFloat("LastInputY", _lastInputY);
    }
    private void UseAoESkill()
    {
        if (Time.time > _nextAttackTime)
        {
            if (isBoss && hasAoeSkill && Time.time > _lastSpecialAttackTime + usingAoeCooldown)
            {
                EnemyEntity enemyEntity = GetComponent<EnemyEntity>();
                if (enemyEntity != null)
                {
                    float currentHpPercent = ((float)enemyEntity.currentHealth / enemyEntity.maxHealth) * 100f;
                    if (currentHpPercent <= currentHpToUseAoe)
                    {

                        _animator.SetBool("isWalking", false);
                        _navMeshAgent.isStopped = true;
                        // Запускаем анимацию атаки
                        _animator.SetTrigger("AoESpec");
                        _lastSpecialAttackTime = Time.time;
                        _nextAttackTime = Time.time + attackRate;

                        return;
                    }
                }
            }
        }
    }

    // Методы
    public void OnSkillAnimationComplete()
    {
        _navMeshAgent.isStopped = false;
        _currentState = State.Chasing;
    }
}
