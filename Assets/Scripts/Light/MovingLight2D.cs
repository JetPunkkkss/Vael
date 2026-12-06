using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Light2D))]
public class MovingLight2D : MonoBehaviour
{
    public enum MoveMode { WanderArea, PatrolWaypoints }

    [Header("Mode Gerak")]
    public MoveMode mode = MoveMode.WanderArea;
    public float moveSpeed = 2f;
    public float smoothTurn = 0.5f; // Makin besar = belokan makin melengkung halus

    [Header("Pengaturan Wander (Terbang Bebas)")]
    public Vector2 areaSize = new Vector2(6f, 3f); // Luas area terbang

    [Header("Pengaturan Patrol (Jalur Titik)")]
    public Transform[] waypoints; // Isi titik tujuan jika pakai mode Patrol

    [Header("Redup - Terang")]
    public float minIntensity = 0.5f;
    public float maxIntensity = 1.3f;
    public float pulseSpeed = 2f;

    private Light2D light2D;
    private Vector3 startPos;
    private Vector3 targetPos;
    private Vector3 currentVelocity;
    private int waypointIndex = 0;
    private float randomOffset;

    void Start()
    {
        light2D = GetComponent<Light2D>();
        startPos = transform.position;
        randomOffset = Random.Range(0f, 100f);

        if (mode == MoveMode.WanderArea)
            PickRandomTarget();
        else if (waypoints.Length > 0)
            targetPos = waypoints[0].position;
    }

    void Update()
    {
        // 1. Efek Redup-Terang
        float wave = (Mathf.Sin((Time.time + randomOffset) * pulseSpeed) + 1f) * 0.5f;
        light2D.intensity = Mathf.Lerp(minIntensity, maxIntensity, wave);

        // 2. Gerak Berpindah Tempat
        if (mode == MoveMode.WanderArea)
        {
            MoveSmoothly();
            if (Vector3.Distance(transform.position, targetPos) < 0.3f)
                PickRandomTarget();
        }
        else if (mode == MoveMode.PatrolWaypoints && waypoints.Length > 0)
        {
            targetPos = waypoints[waypointIndex].position;
            MoveSmoothly();
            if (Vector3.Distance(transform.position, targetPos) < 0.2f)
                waypointIndex = (waypointIndex + 1) % waypoints.Length;
        }
    }

    private void MoveSmoothly()
    {
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPos,
            ref currentVelocity,
            smoothTurn,
            moveSpeed
        );
    }

    private void PickRandomTarget()
    {
        float randX = Random.Range(-areaSize.x * 0.5f, areaSize.x * 0.5f);
        float randY = Random.Range(-areaSize.y * 0.5f, areaSize.y * 0.5f);
        targetPos = startPos + new Vector3(randX, randY, 0f);
    }

    // Menampilkan kotak kuning batas area terbang saat objek diklik di Scene
    private void OnDrawGizmosSelected()
    {
        if (mode == MoveMode.WanderArea)
        {
            Gizmos.color = Color.yellow;
            Vector3 center = Application.isPlaying ? startPos : transform.position;
            Gizmos.DrawWireCube(center, new Vector3(areaSize.x, areaSize.y, 0f));
        }
    }
}