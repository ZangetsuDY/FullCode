using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

public class HidePlaceHandler : MonoBehaviour
{
    [Header("Main Settings")]
    public GameObject hideSelf;
    private bool isPlayerInside = false;

    private TilemapRenderer _tilemapRenderer;

    private void Awake()
    {
        _tilemapRenderer = hideSelf.GetComponent<TilemapRenderer>();
        _tilemapRenderer.enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && hideSelf != null && collision.GetType() == typeof(CapsuleCollider2D))
        {
            isPlayerInside = !isPlayerInside;
            _tilemapRenderer.enabled = false;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && hideSelf != null && collision.GetType() == typeof(CapsuleCollider2D))
        {
            isPlayerInside = false;
            _tilemapRenderer.enabled = true;
        }
    }
}

