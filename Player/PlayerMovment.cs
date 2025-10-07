using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovment : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 3f;
    private Rigidbody2D _rb;
    private Vector2 _moveInput;
    private Vector2 _lastSavedInput;
    private Animator _animator;
    private bool _playingFootsteps = false;
    public float footstepSpeed = 3f;

    private HotbarController _hotbarController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _animator.SetLayerWeight(1, 1f);
        _hotbarController = FindFirstObjectByType<HotbarController>();
    }

    [System.Obsolete]
    void FixedUpdate()
    {
        if (_rb != null)
        {
            if (PauseController.IsGamePaused)
            {
                _rb.velocity = Vector2.zero;
                _animator.SetBool("isWalking", false);
                return;
            }
            _rb.velocity = _moveInput * _moveSpeed;
            if (_rb.velocity.magnitude > 0 && !_playingFootsteps)
            {
                StartFootsteps();
            }
            else if (_rb.velocity.magnitude == 0)
            {
                StopFootsteps();
            }
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        PlayerAttack playerAttack = GetComponent<PlayerAttack>();

        if (playerAttack != null && playerAttack.IsAttacking)
        {
            _lastSavedInput = context.ReadValue<Vector2>();
            _moveInput = Vector2.zero;
            _animator.SetBool("isWalking", false);
            return;
        }
        Vector2 newInput = context.ReadValue<Vector2>();
        if (context.phase == InputActionPhase.Canceled)
        {
            _moveInput = Vector2.zero;
            _lastSavedInput = Vector2.zero;
            _animator.SetBool("isWalking", false);
        }
        else
        {
            _moveInput = newInput;
            _lastSavedInput = newInput;
            if (_moveInput != Vector2.zero)
            {
                _animator.SetFloat("InputX", _moveInput.x);
                _animator.SetFloat("InputY", _moveInput.y);
                _animator.SetFloat("LastInputX", _moveInput.x);
                _animator.SetFloat("LastInputY", _moveInput.y);
                _animator.SetBool("isWalking", true);
            }
        }
    }

    public void RestoreLastMovement()
    {
        if (_lastSavedInput != Vector2.zero)
        {
            _moveInput = _lastSavedInput;
            _animator.SetFloat("InputX", _moveInput.x);
            _animator.SetFloat("InputY", _moveInput.y);
            _animator.SetFloat("LastInputX", _moveInput.x);
            _animator.SetFloat("LastInputY", _moveInput.y);
            _animator.SetBool("isWalking", true);
        }
    }

    void StartFootsteps()
    {
        _playingFootsteps = true;
        InvokeRepeating(nameof(PlayFootstep), 0f, footstepSpeed);

    }

    void StopFootsteps()
    {
        _playingFootsteps = false;
        CancelInvoke(nameof(PlayFootstep));
    }

    void PlayFootstep()
    {
        SoundEffectManager.Play("Footsteps", true);
    }

    // Ìועמהû

    [System.Obsolete]
    public void ForceStopMovement()
    {
        _moveInput = Vector2.zero;
        _rb.velocity = Vector2.zero;
        _animator.SetBool("isWalking", false);
    }
}
