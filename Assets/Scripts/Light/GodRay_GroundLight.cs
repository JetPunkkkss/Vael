using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GodRayLightPulse : MonoBehaviour
{
    public float minIntensity = 0.65f;
    public float maxIntensity = 1.05f;
    public float pulseSpeed = 0.7f;

    private Light2D light2D;
    private float offset;

    void Awake()
    {
        light2D = GetComponent<Light2D>();
        offset = Random.Range(0f, 50f);
    }

    void Update()
    {
        if (light2D == null) return;
        float wave = (Mathf.Sin((Time.time + offset) * pulseSpeed) + 1f) * 0.5f;
        light2D.intensity = Mathf.Lerp(minIntensity, maxIntensity, wave);
    }
}