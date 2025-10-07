using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightController : MonoBehaviour
{
    [Header("Main Settings")]
    public int minIntensity;
    public int maxIntensity;
    public float speed = 1f;

    private Light2D light2d;


    void Start()
    {
        light2d = GetComponentInChildren<Light2D>();
        if (light2d == null)
        {
            Debug.LogError("На объекте отсутствует компонент Light2D");
        }
    }
    void Update()
    {
        if (light2d != null)
        {
            float pingPong = Mathf.PingPong(Time.time * speed, 1f);
            float currentIntensity = Mathf.Lerp(minIntensity, maxIntensity, pingPong);
            light2d.intensity = currentIntensity;
        }
    }
}
