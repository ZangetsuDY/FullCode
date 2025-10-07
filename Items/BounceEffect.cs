using UnityEngine;
using System.Collections;

public class BounceEffect : MonoBehaviour
{
    [Header("Bounce Settings")]
    public float bounceHeight = 0.3f;
    public float bounceDuration = 0.4f;
    public int bounceCount = 2;
    [Header("Float Settings")]
    private float _floatHeight = 0.05f;
    private float _floatSpeed;
    private bool _enableFloating = true;
    private Vector3 _startPosition;
    private bool _isFloating;

    public void StartBounce()
    {
        _startPosition = transform.position;
        _floatSpeed = Random.Range(1f, 3f);
        StartCoroutine(BounceHandler());
    }

    private IEnumerator BounceHandler()
    {
        float localHeight = bounceHeight;
        float localDuration = bounceDuration;

        for (int i = 0; i < bounceCount; i++)
        {
            yield return Bounce(_startPosition, localHeight, localDuration / 2);
            localHeight *= 0.5f;
            localDuration *= 0.8f;
        }

        transform.position = _startPosition;

        if (_enableFloating)
        {
            _isFloating = true;
            StartCoroutine(FloatEffect());
        }
    }


    private IEnumerator Bounce(Vector3 start, float height, float duration)
    {
        Vector3 peak = start + Vector3.up * height;
        float elaspeed = 0f;

        while (elaspeed < duration)
        {
            transform.position = Vector3.Lerp(start, peak, elaspeed / duration);
            elaspeed += Time.deltaTime;
            yield return null;
        }

        elaspeed = 0f;
        while (elaspeed < duration)
        {
            transform.position = Vector3.Lerp(peak, start, elaspeed / duration);
            elaspeed += Time.deltaTime;
            yield return null;
        }
    }

    private IEnumerator FloatEffect()
    {
        while (_isFloating)
        {
            float yOffset = Mathf.Sin(Time.time * _floatSpeed) * _floatHeight;
            transform.position = _startPosition + new Vector3(0f, yOffset, 0f);
            yield return null;
        }
    }
}
