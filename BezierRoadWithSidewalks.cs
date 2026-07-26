using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
[ExecuteAlways]
public class BezierRoadWithSidewalks : MonoBehaviour
{
    [Header("Control Points (Level 3)")]
    public Transform p0; // Titik Awal
    public Transform p1; // Kontrol Awal
    public Transform p2; // Kontrol Akhir
    public Transform p3; // Titik Akhir

    [Header("Road Settings (Level 4 & 5)")]
    [Range(5, 100)] public int segmentCount = 30; // Resolusi kehalusan kurva
    public float roadWidth = 4.0f;                // Lebar jalan utama
    public float textureTiling = 5.0f;            // Pengulangan UV tekstur

    [Header("Sidewalk / Trotoar Settings")]
    public float sidewalkWidth = 1.0f;            // Lebar trotoar
    public float sidewalkHeight = 0.3f;           // Tinggi trotoar

    private Mesh roadMesh;

    private void Update()
    {
        if (p0 != null && p1 != null && p2 != null && p3 != null)
        {
            GenerateRoad();
        }
    }

    public void GenerateRoad()
    {
        MeshFilter mf = GetComponent<MeshFilter>();
        if (roadMesh == null)
        {
            roadMesh = new Mesh();
            roadMesh.name = "Procedural Road with Sidewalks";
            mf.sharedMesh = roadMesh;
        }

        roadMesh.Clear();

        // 1. Profil Penampang (8 Titik Relatif)
        int profilePointsCount = 8;
        int profileSegments = profilePointsCount - 1; // 7 bidang di antara 8 titik

        int vertCount = (segmentCount + 1) * profilePointsCount;
        Vector3[] vertices = new Vector3[vertCount];
        Vector2[] uvs = new Vector2[vertCount];
        int[] triangles = new int[segmentCount * profileSegments * 6];

        // Definisi offset relatif 2D: (Offset Samping X, Offset Tinggi Y)
        float halfRoad = roadWidth * 0.5f;
        Vector2[] profileOffsets = new Vector2[]
        {
            new Vector2(-halfRoad - sidewalkWidth, 0),              // 0: Dasar luar kiri
            new Vector2(-halfRoad - sidewalkWidth, sidewalkHeight),  // 1: Atas luar kiri
            new Vector2(-halfRoad,                 sidewalkHeight),  // 2: Atas dalam kiri
            new Vector2(-halfRoad,                 0),              // 3: Pinggir jalan kiri
            new Vector2( halfRoad,                 0),              // 4: Pinggir jalan kanan
            new Vector2( halfRoad,                 sidewalkHeight),  // 5: Atas dalam kanan
            new Vector2( halfRoad + sidewalkWidth, sidewalkHeight),  // 6: Atas luar kanan
            new Vector2( halfRoad + sidewalkWidth, 0)               // 7: Dasar luar kanan
        };

        int triIndex = 0;

        for (int i = 0; i <= segmentCount; i++)
        {
            float t = (float)i / segmentCount;

            // LEVEL 3: Hitung Posisi Kurva & Tangent
            Vector3 centerPos = GetCubicBezierPoint(p0.position, p1.position, p2.position, p3.position, t);
            Vector3 tangent = GetCubicBezierTangent(p0.position, p1.position, p2.position, p3.position, t).normalized;

            // LEVEL 4: Hitung Vektor Samping (Right) dan Vektor Atas (Up)
            Vector3 right = Vector3.Cross(Vector3.up, tangent).normalized;
            if (right == Vector3.zero) right = Vector3.right;
            Vector3 up = Vector3.Cross(tangent, right).normalized;

            // Konversi ke Local Space
            Vector3 localCenter = transform.InverseTransformPoint(centerPos);
            Vector3 localRight = transform.InverseTransformDirection(right);
            Vector3 localUp = transform.InverseTransformDirection(up);

            int currentRingOffset = i * profilePointsCount;

            // Buat 8 Vertex untuk ring profil saat ini
            for (int p = 0; p < profilePointsCount; p++)
            {
                int vertIdx = currentRingOffset + p;
                Vector2 offset = profileOffsets[p];

                // Geser posisi titik berdasarkan koordinat lokal (Right & Up)
                vertices[vertIdx] = localCenter + (localRight * offset.x) + (localUp * offset.y);
                
                // Koordinat UV
                uvs[vertIdx] = new Vector2((float)p / profileSegments, t * textureTiling);
            }

            // LEVEL 5: Hubungkan Ring Saat Ini dengan Ring Berikutnya (Triangles)
            if (i < segmentCount)
            {
                int nextRingOffset = (i + 1) * profilePointsCount;

                for (int s = 0; s < profileSegments; s++)
                {
                    int curr = currentRingOffset + s;
                    int next = nextRingOffset + s;

                    // Segitiga 1
                    triangles[triIndex++] = curr;
                    triangles[triIndex++] = next;
                    triangles[triIndex++] = curr + 1;

                    // Segitiga 2
                    triangles[triIndex++] = curr + 1;
                    triangles[triIndex++] = next;
                    triangles[triIndex++] = next + 1;
                }
            }
        }

        // Tetapkan Data ke Mesh
        roadMesh.vertices = vertices;
        roadMesh.uv = uvs;
        roadMesh.triangles = triangles;
        roadMesh.RecalculateNormals(); // Menghitung arah pantulan cahaya pada trotoar
        roadMesh.RecalculateBounds();
    }

    // Rumus Matematika Kurva Bézier Kubik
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

    // Turunan Pertama Kurva Bézier (Vektor Tangent/Arah Jalan)
    private Vector3 GetCubicBezierTangent(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float u = 1 - t;
        return 3 * u * u * (p1 - p0) +
               6 * u * t * (p2 - p1) +
               3 * t * t * (p3 - p2);
    }
}