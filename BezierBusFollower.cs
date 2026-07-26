using UnityEngine;

public class BezierBusFollower : MonoBehaviour
{
    [Header("Control Points Jalan (Level 3)")]
    public Transform p0; // Titik Awal Jalan
    public Transform p1; // Kontrol Awal
    public Transform p2; // Kontrol Akhir
    public Transform p3; // Titik Akhir Jalan

    [Header("Pengaturan Pergerakan Bus")]
    public float speed = 5f;             // Kecepatan jalan Bus
    public float heightOffset = 0.0f;     // Penyesuaian tinggi roda agar tepat di atas permukaan jalan
    public bool isLooping = true;        // Apakah Bus akan mengulang dari awal setelah sampai ujung

    [Header("Status Perjalanan")]
    [Range(0f, 1f)] public float t = 0f;  // Parameter t (0 = Awal Jalan, 1 = Ujung Jalan)

    private void Update()
    {
        if (p0 == null || p1 == null || p2 == null || p3 == null) return;

        // 1. Gerakkan nilai parameter t berdasarkan kecepatan dan waktu
        // Memperkirakan jarak kasar agar kecepatan terkesan konstan
        float estimatedCurveLength = Vector3.Distance(p0.position, p3.position);
        float deltaT = (speed / estimatedCurveLength) * Time.deltaTime;
        
        t += deltaT;

        // Pengaturan Looping
        if (t > 1f)
        {
            if (isLooping)
            {
                t %= 1f; // Kembalikan nilai t ke awal (0)
            }
            else
            {
                t = 1f; // Berhenti di ujung jalan
            }
        }

        // 2. Hitung Posisi Bus pada Kurva B(t)
        Vector3 positionOnCurve = GetCubicBezierPoint(p0.position, p1.position, p2.position, p3.position, t);

        // 3. Hitung Arah Tangent (Arah Hadap) B'(t)
        Vector3 tangent = GetCubicBezierTangent(p0.position, p1.position, p2.position, p3.position, t).normalized;

        // 4. Update Posisi Bus (ditambah offset tinggi roda)
        transform.position = positionOnCurve + Vector3.up * heightOffset;

        // 5. Update Rotasi Bus agar menghadap ke arah laju jalan
        if (tangent != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(tangent, Vector3.up);
        }
    }

    // --- RUMUS MATEMATIKA KURVA BÉZIER KUBIK ---
    // B(t) = (1-t)³P₀ + 3(1-t)²t P₁ + 3(1-t)t² P₂ + t³P₃
    private Vector3 GetCubicBezierPoint(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;
        float uuu = uu * u;
        float ttt = tt * t;

        Vector3 p = uuu * p0;
        p += 3 * uu * t * p1;
        p += 3 * u * tt * p2;
        p += ttt * p3;

        return p;
    }

    // --- TURUNAN PERTAMA KURVA BÉZIER (Arah Hadap / Vektor Tangent) ---
    // B'(t) = 3(1-t)²(P₁ - P₀) + 6(1-t)t(P₂ - P₁) + 3t²(P₃ - P₂)
    private Vector3 GetCubicBezierTangent(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float u = 1 - t;
        return 3 * u * u * (p1 - p0) +
               6 * u * t * (p2 - p1) +
               3 * t * t * (p3 - p2);
    }
}