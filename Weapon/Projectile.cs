using System;
using System.Collections;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    private int _damage;
    public int manaCost = 0;
    public float lifetime = 5f;
    private Vector2 _direction;
    public GameObject ImpactParticlePrefab;

    public void Initialize(int damageAmount, Vector2 dir)
    {
        _damage = damageAmount;
        _direction = dir.normalized;
        StartCoroutine(DestroyAfterDelay());
    }

    private void Update()
    {
        transform.position += (Vector3)(_direction * _speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Player") || collision.transform.IsChildOf(GameObject.FindGameObjectWithTag("Player").transform))
        {
            return;
        }
        if (collision.CompareTag("ProjectileCollider") || collision.CompareTag("PlacedObject"))
        {
            Destroy(gameObject);
            ParticleExplode();
        }
        if (collision.TryGetComponent(out EnemyEntity enemyEntity))
        {
            enemyEntity.TakeDamage(_damage);
            Destroy(gameObject);
            ParticleExplode();
        }
    }

    private IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(lifetime);
        if (gameObject != null)
        {
            Destroy(gameObject);
        }
    }

    private void ParticleExplode()
    {
        if (ImpactParticlePrefab != null)
        {
            GameObject particleEffect = Instantiate(ImpactParticlePrefab, transform.position, Quaternion.identity);
            Destroy(particleEffect, 2f);
        }
    }
}
