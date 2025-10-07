using UnityEngine;
public class CloudShadowMovement : MonoBehaviour
{
    [System.Serializable]
    public class CloudShadowSettings
    {
        public float speed = 1f;
        public float alpha = 0.3f;
        public Vector2 direction = Vector2.right;
        public float startX = -10f;
        public float startY = 0f;
        public float resetX = 10f;
        public float resetY = 0f;
    }
    [SerializeField] private CloudShadowSettings[] shadowSettings;
    private SpriteRenderer[] shadowSprites;
    private void Start()
    {
        InitializeShadows();
    }
    private void InitializeShadows()
    {
        if (shadowSettings == null || shadowSettings.Length == 0)
        {
            Debug.LogWarning("No shadow settings defined!");
            return;
        }
        shadowSprites = new SpriteRenderer[shadowSettings.Length];

        for (int i = 0; i < shadowSettings.Length; i++)
        {
            GameObject shadowObj = new GameObject($"CloudShadow_{i}");
            shadowObj.transform.SetParent(transform);
            shadowObj.transform.localPosition = Vector3.zero;

            SpriteRenderer sprite = shadowObj.AddComponent<SpriteRenderer>();
            sprite.sprite = GetComponent<SpriteRenderer>().sprite;
            sprite.sortingOrder = 1;
            sprite.spriteSortPoint = SpriteSortPoint.Pivot;

            Color shadowColor = Color.black;
            shadowColor.a = shadowSettings[i].alpha;
            sprite.color = shadowColor;

            shadowSprites[i] = sprite;
        }
    }
    private void Update()
    {
        MoveShadows();
    }
    private void MoveShadows()
    {
        if (shadowSprites == null) return;

        for (int i = 0; i < shadowSprites.Length; i++)
        {
            if (shadowSprites[i] != null)
            {
                shadowSprites[i].transform.Translate(
                    shadowSettings[i].direction * shadowSettings[i].speed * Time.deltaTime
                );

                if ((shadowSettings[i].direction.x > 0 && shadowSprites[i].transform.position.x >= shadowSettings[i].resetX) ||
                       (shadowSettings[i].direction.x < 0 && shadowSprites[i].transform.position.x <= shadowSettings[i].resetX) ||
                       (shadowSettings[i].direction.y > 0 && shadowSprites[i].transform.position.y >= shadowSettings[i].resetY) ||
                       (shadowSettings[i].direction.y < 0 && shadowSprites[i].transform.position.y <= shadowSettings[i].resetY))
                {
                    Vector3 newPosition = shadowSprites[i].transform.position;
                    newPosition.x = shadowSettings[i].startX;
                    newPosition.y = shadowSettings[i].startY;
                    shadowSprites[i].transform.position = newPosition;
                }
            }
        }
    }
}