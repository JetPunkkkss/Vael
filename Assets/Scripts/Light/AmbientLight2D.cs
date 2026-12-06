using UnityEngine;
using UnityEngine.Rendering.Universal; // Wajib untuk Light 2D di URP

[RequireComponent(typeof(Light2D))]
public class AmbientLight2D : MonoBehaviour
{
    [Header("Redup - Terang (Pulse)")]
    public float minIntensity = 0.5f;
    public float maxIntensity = 1.2f;
    public float pulseSpeed = 1.5f;
    public bool useOrganicFlicker = false; // Centang jika ingin kedipan acak (seperti api/hutan)

    [Header("Gerakan (Sway / Melayang)")]
    public bool enableMovement = true;
    public Vector2 moveRange = new Vector2(0.3f, 0.2f); // Jarak gerak X dan Y
    public float moveSpeed = 1f;

    private Light2D light2D;
    private Vector3 startLocalPos;
    private float randomOffset;

    void Start()
    {
        light2D = GetComponent<Light2D>();
        startLocalPos = transform.localPosition;

        // Acak titik mulai agar tiap lampu tidak bergerak/berkedip barengan
        randomOffset = Random.Range(0f, 100f);
    }

    void Update()
    {
        float t = Time.time + randomOffset;

        // 1. Atur Redup-Terang
        float wave = useOrganicFlicker
            ? Mathf.PerlinNoise(t * pulseSpeed, 0f)
            : (Mathf.Sin(t * pulseSpeed) + 1f) * 0.5f;

        light2D.intensity = Mathf.Lerp(minIntensity, maxIntensity, wave);

        // 2. Atur Gerakan Halus
        if (enableMovement)
        {
            float offsetX = Mathf.Sin(t * moveSpeed) * moveRange.x;
            float offsetY = Mathf.Cos(t * moveSpeed * 0.8f) * moveRange.y;
            transform.localPosition = startLocalPos + new Vector3(offsetX, offsetY, 0f);
        }
    }
}