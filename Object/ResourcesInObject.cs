using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ResourcesInObject : MonoBehaviour
{
    [Header("Main Settings")]
    public int amountTotalHit;
    public AudioClip hitSound;
    public AudioClip hitSound2;
    public AudioClip destroySound;
    public GameObject hitProjectile;
    public GameObject objectAfterTestroyParent;
    public bool hasTileRuleParent;
    [Header("Needed Instrument")]
    public bool Axe;
    public bool PickAxe;

    private int _currentHit;

    private TileManager _tileManager;
    private Vector3Int tilePosition;

    private void Start()
    {
        _currentHit = amountTotalHit;
        _tileManager = FindFirstObjectByType<TileManager>();
    }

    public void HitCheckAxe(int hitDamage)
    {
        TakeHit(hitDamage);
    }
    public void HitCheckPickAxe(int hitDamage)
    {
        TakeHit(hitDamage);
    }
    public void TakeHit(int hitDamage)
    {
        _currentHit -= hitDamage;
        DetectSuccesfulExtraction();
        if (hitProjectile)
        {
            StartCoroutine(HitVFX());
        }
    }
    private void DetectSuccesfulExtraction()
    {
        if (_currentHit <= 0)
        {
            DropSystem dropSystem = GetComponent<DropSystem>();
            if (dropSystem != null)
            {
                dropSystem.DropItem(transform.position);
            }

            Vector3Int tilePosition = new Vector3Int(
                Mathf.FloorToInt(transform.position.x),
                Mathf.FloorToInt(transform.position.y),
                0
            );
            if (_tileManager != null && _tileManager.destroyWallMap != null && hasTileRuleParent)
            {
                _tileManager.destroyWallMap.SetTile(tilePosition, null);
            }

            SetMiddleObjectBeforeDestroy();
            Destroy(gameObject);
        }
    }
    private void SetMiddleObjectBeforeDestroy()
    {
        if (objectAfterTestroyParent != null)
        {
            Instantiate(objectAfterTestroyParent, transform.position, Quaternion.identity);
        }
    }

    private IEnumerator HitVFX()
    {
        if (hitProjectile != null)
        {
            hitProjectile.SetActive(true);
            yield return new WaitForSeconds(0.5f);
            hitProjectile.SetActive(false);
        }
    }
}
