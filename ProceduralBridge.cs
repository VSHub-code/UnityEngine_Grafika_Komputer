using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
[ExecuteAlways]
public class ProceduralBridge : MonoBehaviour
{
    [Header("Control Points Jembatan (Level 3)")]
    public Transform p0; // Ujung Kiri
    public Transform p1; // Kontrol Lengkung Kiri
    public Transform p2; // Kontrol Lengkung Kanan
    public Transform p3; // Ujung Kanan

    [Header("Pengaturan Lantai / Gelagar Jembatan (Level 4 & 5)")]
    [Range(10, 100)] public int segmentCount = 30; // Resolusi kehalusan lengkungan
    public float bridgeWidth = 4.0f;                // Lebar jalan jembatan
    public float bridgeThickness = 0.6f;            // Ketebalan lantai jembatan
    public float textureTiling = 5.0f;             // Pengulangan UV tekstur

    [Header("Pengaturan Tiang Penopang / Pillars (Level 1 & 5)")]
    public int pillarCount = 3;                   // Jumlah tiang di bawah jembatan
    public float pillarWidth = 1.0f;               // Lebar tiang
    public float pillarDepth = 1.0f;               // Ketebalan tiang
    public float groundY = -5.0f;                  // Ketinggian dasar tanah/sungai

    private Mesh bridgeMesh;

    private void Update()
    {
        // Regenerasi otomatis di Scene View saat posisi Control Points digeser
        if (p0 != null && p1 != null && p2 != null && p3 != null)
        {
            GenerateBridge();
        }
    }

    public void GenerateBridge()
    {
        MeshFilter mf = GetComponent<MeshFilter>();
        if (bridgeMesh == null)
        {
            bridgeMesh = new Mesh();
            bridgeMesh.name = "Procedural 3D Bridge";
            mf.sharedMesh = bridgeMesh;
        }

        bridgeMesh.Clear();

        List<Vector3> vertices = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        List<int> triangles = new List<int>();

        // =========================================================================
        // 1. GENERASI GELAGAR / LANTAI JEMBATAN 3D (DECK EXTRUSION)
        // =========================================================================
        float halfW = bridgeWidth * 0.5f;
        float halfT = bridgeThickness * 0.5f;

        // Profil penampang persegi 3D (4 titik lokal)
        Vector2[] deckProfile = new Vector2[]
        {
            new Vector2(-halfW,  halfT), // 0: Kiri-Atas
            new Vector2( halfW,  halfT), // 1: Kanan-Atas
            new Vector2( halfW, -halfT), // 2: Kanan-Bawah
            new Vector2(-halfW, -halfT)  // 3: Kiri-Bawah
        };

        for (int i = 0; i <= segmentCount; i++)
        {
            float t = (float)i / segmentCount;

            // Hitung Posisi Kurva B(t) dan Tangent B'(t)
            Vector3 centerPos = GetCubicBezierPoint(p0.position, p1.position, p2.position, p3.position, t);
            Vector3 tangent = GetCubicBezierTangent(p0.position, p1.position, p2.position, p3.position, t).normalized;

            // Vektor Samping (Right) dan Atas (Up)
            Vector3 right = Vector3.Cross(Vector3.up, tangent).normalized;
            if (right == Vector3.zero) right = Vector3.right;
            Vector3 up = Vector3.Cross(tangent, right).normalized;

            Vector3 localCenter = transform.InverseTransformPoint(centerPos);
            Vector3 localRight = transform.InverseTransformDirection(right);
            Vector3 localUp = transform.InverseTransformDirection(up);

            int currentRingIndex = vertices.Count;

            // Buat 4 titik profil persegi 3D mengelilingi lintasan kurva
            for (int p = 0; p < 4; p++)
            {
                Vector2 offset = deckProfile[p];
                Vector3 vertPos = localCenter + (localRight * offset.x) + (localUp * offset.y);
                
                vertices.Add(vertPos);
                uvs.Add(new Vector2((float)p / 3f, t * textureTiling));
            }

            // Hubungkan titik penampang menjadi Segitiga Mesh (Triangles)
            if (i < segmentCount)
            {
                int curr = currentRingIndex;
                int next = currentRingIndex + 4;

                for (int p = 0; p < 4; p++)
                {
                    int nextP = (p + 1) % 4;

                    // Segitiga 1
                    triangles.Add(curr + p);
                    triangles.Add(next + p);
                    triangles.Add(curr + nextP);

                    // Segitiga 2
                    triangles.Add(curr + nextP);
                    triangles.Add(next + p);
                    triangles.Add(next + nextP);
                }
            }
        }

        // =========================================================================
        // 2. GENERASI TIANG PENOPANG (PILLARS) HINGGA DASAR SUNGAI/LEMBAH
        // =========================================================================
        for (int k = 1; k <= pillarCount; k++)
        {
            float t = (float)k / (pillarCount + 1);

            // Cari titik sampel di sepanjang lantai jembatan
            Vector3 deckPos = GetCubicBezierPoint(p0.position, p1.position, p2.position, p3.position, t);
            Vector3 localDeckPos = transform.InverseTransformPoint(deckPos);
            float localGroundY = transform.InverseTransformPoint(new Vector3(deckPos.x, groundY, deckPos.z)).y;

            int pStart = vertices.Count;

            float pHalfW = pillarWidth * 0.5f;
            float pHalfD = pillarDepth * 0.5f;

            // 4 Vertex Atas (Menempel di Bawah Lantai Jembatan)
            vertices.Add(localDeckPos + new Vector3(-pHalfW, -halfT, -pHalfD)); // 0
            vertices.Add(localDeckPos + new Vector3( pHalfW, -halfT, -pHalfD)); // 1
            vertices.Add(localDeckPos + new Vector3( pHalfW, -halfT,  pHalfD)); // 2
            vertices.Add(localDeckPos + new Vector3(-pHalfW, -halfT,  pHalfD)); // 3

            // 4 Vertex Bawah (Menancap di Dasar GroundY)
            vertices.Add(new Vector3(localDeckPos.x - pHalfW, localGroundY, localDeckPos.z - pHalfD)); // 4
            vertices.Add(new Vector3(localDeckPos.x + pHalfW, localGroundY, localDeckPos.z - pHalfD)); // 5
            vertices.Add(new Vector3(localDeckPos.x + pHalfW, localGroundY, localDeckPos.z + pHalfD)); // 6
            vertices.Add(new Vector3(localDeckPos.x - pHalfW, localGroundY, localDeckPos.z + pHalfD)); // 7

            for (int v = 0; v < 8; v++) uvs.Add(Vector2.zero);

            // Segitiga Sisi Balok Tiang Penopang (6 Sisi / 12 Triangles)
            int[] pillarTris = new int[]
            {
                // Sisi Depan
                pStart+0, pStart+1, pStart+5,  pStart+0, pStart+5, pStart+4,
                // Sisi Kanan
                pStart+1, pStart+2, pStart+6,  pStart+1, pStart+6, pStart+5,
                // Sisi Belakang
                pStart+2, pStart+3, pStart+7,  pStart+2, pStart+7, pStart+6,
                // Sisi Kiri
                pStart+3, pStart+0, pStart+4,  pStart+3, pStart+4, pStart+7,
                // Sisi Bawah (Dasar)
                pStart+4, pStart+5, pStart+6,  pStart+4, pStart+6, pStart+7
            };

            triangles.AddRange(pillarTris);
        }

        // Applikasikan Data ke Mesh
        bridgeMesh.vertices = vertices.ToArray();
        bridgeMesh.uv = uvs.ToArray();
        bridgeMesh.triangles = triangles.ToArray();
        bridgeMesh.RecalculateNormals(); // Menghitung arah bayangan dan pencahayaan
        bridgeMesh.RecalculateBounds();
    }

    // --- RUMUS MATEMATIKA KURVA BÉZIER KUBIK (LEVEL 3) ---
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

    // --- TURUNAN PERTAMA KURVA BÉZIER (Vektor Tangent/Arah Jembatan) ---
    private Vector3 GetCubicBezierTangent(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float u = 1 - t;
        return 3 * u * u * (p1 - p0) +
               6 * u * t * (p2 - p1) +
               3 * t * t * (p3 - p2);
    }
}
