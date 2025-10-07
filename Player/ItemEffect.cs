using UnityEngine;

public class ItemEffect : MonoBehaviour
{
    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void HealEffect()
    {
        _animator.SetTrigger("Healing");
    }

    public void HealMPEffect()
    {
        _animator.SetTrigger("ManaHeal");
    }

}
