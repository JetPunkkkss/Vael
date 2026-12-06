using System.Collections;
using UnityEngine;

public class InteractiveGrass : MonoBehaviour
{
    [Header("Pengaturan Lengkungan Sentuhan")]
    public float bendStrength = 0.35f; // Seberapa jauh pucuk rumput melengkung
    public float bendSpeed = 14f;      // Kecepatan melengkung saat tersentuh MC
    public float returnSpeed = 8f;     // Kecepatan membal kembali

    private SpriteRenderer sr;
    private MaterialPropertyBlock propBlock;
    private Coroutine swayCoroutine;
    private float currentBend;

    private static readonly int TouchBendID = Shader.PropertyToID("_TouchBend");

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        propBlock = new MaterialPropertyBlock();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Pastikan arah lengkungan selalu menjauh dari MC meski sprite di-flip
            float flipSign = (transform.lossyScale.x < 0f ? -1f : 1f) * (sr != null && sr.flipX ? -1f : 1f);
            float direction = ((transform.position.x - collision.transform.position.x) >= 0f ? 1f : -1f) * flipSign;

            if (swayCoroutine != null) StopCoroutine(swayCoroutine);
            swayCoroutine = StartCoroutine(SwayGrass(direction * bendStrength));
        }
    }

    private IEnumerator SwayGrass(float targetBend)
    {
        // Fase 1: Pucuk rumput melengkung menjauh dari MC
        float t = 0f;
        float startBend = currentBend;
        while (t < 1f)
        {
            t += Time.deltaTime * bendSpeed;
            SetBend(Mathf.Lerp(startBend, targetBend, t));
            yield return null;
        }

        // Fase 2: Membal kembali secara elastis
        float elapsed = 0f;
        float duration = 0.8f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime * returnSpeed;
            float damper = 1f - (elapsed / duration);
            float bounce = Mathf.Sin(elapsed * 10f) * targetBend * 0.4f * damper;
            SetBend(bounce);
            yield return null;
        }

        SetBend(0f);
    }

    private void SetBend(float value)
    {
        currentBend = value;
        if (sr == null) return;
        sr.GetPropertyBlock(propBlock);
        propBlock.SetFloat(TouchBendID, value);
        sr.SetPropertyBlock(propBlock);
    }
}