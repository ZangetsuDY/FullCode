using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class MapTransition : MonoBehaviour
{
    [SerializeField] PolygonCollider2D mapBoundry;
    CinemachineConfiner2D confiner;
    [SerializeField] Direction direction;
    [SerializeField] Transform teleportTargetPosition;
    [SerializeField] float additivePos = 2f;
    [SerializeField] private CanvasGroup fadePanel;
    public GameObject fadePanelOnOff;
    [SerializeField] private float fadeDuration = 0.5f;
    enum Direction { Up, Down, Left, Right, Teleport }

    private CapsuleCollider2D _capsuleCollider2D;

    void Start()
    {
        fadePanelOnOff.SetActive(false);
    }

    private void Awake()
    {
        confiner = FindFirstObjectByType<CinemachineConfiner2D>();
        _capsuleCollider2D = GetComponent<CapsuleCollider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && collision.GetType() == typeof(CapsuleCollider2D))
        {
            fadePanelOnOff.SetActive(true);
            StartCoroutine(HandleTransition(collision.gameObject));
        }
    }
    private IEnumerator HandleTransition(GameObject player)
    {
        // Затемняем экран
        PauseController.SetPause(true);
        yield return StartCoroutine(FadeScreen(1f));

        // Полное затемнение и перенос камеры
        yield return new WaitForSeconds(0.1f);
        confiner.BoundingShape2D = mapBoundry;

        // Тп игрока
        UpdatePlayerPosition(player);
        
        // Время на перенос камеры
        yield return new WaitForSeconds(1f);

        // Осветление
        PauseController.SetPause(false);
        yield return StartCoroutine(FadeScreen(0f));
        fadePanelOnOff.SetActive(false);
    }

    private IEnumerator FadeScreen(float targetAlpha)
    {
        float startAlpha = fadePanel.alpha;
        float elapsedTime = 0;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float currentAlpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / fadeDuration);
            fadePanel.alpha = currentAlpha;
            yield return null;
        }
        fadePanel.alpha = targetAlpha;
    }

    private void UpdatePlayerPosition(GameObject player)
    {
        if (direction == Direction.Teleport)
        {
            player.transform.position = teleportTargetPosition.position;

            return;
        }
        Vector3 newPos = player.transform.position;

        switch (direction)
        {
            case Direction.Up:
                newPos.y += additivePos;
                break;
            case Direction.Down:
                newPos.y -= additivePos;
                break;
            case Direction.Left:
                newPos.x += additivePos;
                break;
            case Direction.Right:
                newPos.x -= additivePos;
                break;

        }

        player.transform.position = newPos;
    }
}
