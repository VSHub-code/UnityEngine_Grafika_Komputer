using UnityEngine;

public class BezierCatFollower : MonoBehaviour
{
    [Header("Control Points Jalan (Level 3)")]
    public Transform p0;
    public Transform p1;
    public Transform p2;
    public Transform p3;

    [Header("Pengaturan Posisi Trotoar")]
    public float speed = 2.0f;               // Kecepatan jalan kucing (lebih lambat dari Bus)
    public float sidewalkOffset = 2.5f;       // Jarak offset dari tengah jalan ke trotoar (+ Kanan, - Kiri)
    public float heightOffset = 0.35f;        // Ketinggian di atas trotoar
    public bool isLooping = true;

    [Range(0f, 1f)] public float t = 0f;

    private void Update()
    {
        if (p0 == null || p1 == null || p2 == null || p3 == null) return;

        // 1. Inkremen parameter t berdasarkan waktu
        float estimatedLength = Vector3.Distance(p0.position, p3.position);
        t += (speed / estimatedLength) * Time.deltaTime;

        if (t > 1f)
        {
            if (isLooping) t %= 1f;
            else t = 1f;
        }

        // 2. Hitung Titik Tengah Kurva B(t) & Tangent B'(t)
        Vector3 centerPos = GetCubicBezierPoint(p0.position, p1.position, p2.position, p3.position, t);
        Vector3 tangent = GetCubicBezierTangent(p0.position, p1.position, p2.position, p3.position, t).normalized;

        // 3. Vektor Samping (Right Vector) untuk Geser ke Trotoar
        Vector3 right = Vector3.Cross(Vector3.up, tangent).normalized;
        if (right == Vector3.zero) right = Vector3.right;

        // 4. Hitung Posisi Akhir Kucing di Atas Trotoar
        Vector3 sidewalkPosition = centerPos + (right * sidewalkOffset) + (Vector3.up * heightOffset);

        transform.position = sidewalkPosition;

        // 5. Rotasi Kucing Menghadap ke Arah Laju
        if (tangent != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(tangent, Vector3.up);
        }
    }

    // Rumus Kurva Bézier Kubik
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

    // Turunan Kurva (Tangent)
    private Vector3 GetCubicBezierTangent(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float u = 1 - t;
        return 3 * u * u * (p1 - p0) +
               6 * u * t * (p2 - p1) +
               3 * t * t * (p3 - p2);
    }
}