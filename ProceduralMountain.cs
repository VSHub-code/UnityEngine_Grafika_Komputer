using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
[ExecuteAlways]
public class ProceduralMountain : MonoBehaviour
{
    [Header("Ukuran & Resolusi Grid (Level 4 & 5)")]
    [Range(10, 250)] public int gridSizeX = 60;   // Jumlah pembagian grid X
    [Range(10, 250)] public int gridSizeZ = 60;   // Jumlah pembagian grid Z
    public Vector2 mountainSize = new Vector2(50f, 50f); // Panjang & lebar fisik gunung
    public float maxHeight = 15f;                 // Ketinggian puncak gunung

    [Header("Pengaturan Perlin Noise (Surface Representation)")]
    public float noiseScale = 0.04f;              // Skala kerapatan lekukan gunung
    [Range(1, 6)] public int octaves = 4;        // Ketingkatan detail (Layer noise)
    [Range(0f, 1f)] public float persistence = 0.5f; // Pengaruh detail kecil terhadap bentuk dasar
    public float lacunarity = 2.0f;               // Skala frekuensi antarlayer
    public Vector2 noiseOffset;                   // Variasi acak posisi gunung

    [Header("Bentuk Gunung (Radial Falloff)")]
    [Range(0.5f, 5f)] public float peakSharpness = 2.0f; // Kejelakan puncak (makin tinggi makin lancip)

    private Mesh mountainMesh;

    private void Update()
    {
        GenerateMountain();
    }

    public void GenerateMountain()
    {
        MeshFilter mf = GetComponent<MeshFilter>();
        if (mountainMesh == null)
        {
            mountainMesh = new Mesh();
            mountainMesh.name = "Procedural 3D Mountain";
            mf.sharedMesh = mountainMesh;
        }

        mountainMesh.Clear();

        int vertCount = (gridSizeX + 1) * (gridSizeZ + 1);
        Vector3[] vertices = new Vector3[vertCount];
        Vector2[] uvs = new Vector2[vertCount];
        int[] triangles = new int[gridSizeX * gridSizeZ * 6];

        // =========================================================================
        // 1. LEVEL 4: SURFACE REPRESENTATION (Y = f(X, Z))
        // =========================================================================
        int vIndex = 0;
        for (int z = 0; z <= gridSizeZ; z++)
        {
            for (int x = 0; x <= gridSizeX; x++)
            {
                // Koordinat ter-normalisasi (0 hingga 1)
                float percentX = (float)x / gridSizeX;
                float percentZ = (float)z / gridSizeZ;

                // Posisi fisik X dan Z di ruang 3D (berpusat di tengah)
                float posX = (percentX - 0.5f) * mountainSize.x;
                float posZ = (percentZ - 0.5f) * mountainSize.y;

                // Hitung Fungsi Radial Falloff (Fungsi matematika pembentuk kubah puncak)
                float distX = (percentX - 0.5f) * 2.0f; // Jarak relatif (-1 hingga 1)
                float distZ = (percentZ - 0.5f) * 2.0f;
                float distanceFromCenter = Mathf.Sqrt(distX * distX + distZ * distZ);
                float falloff = Mathf.Clamp01(1.0f - Mathf.Pow(distanceFromCenter, peakSharpness));

                // Hitung Ketinggian Y menggunakan Perlin Noise Multi-Octave (FBM)
                float noiseHeight = CalculateFBMHeight(posX, posZ);
                float finalY = noiseHeight * falloff * maxHeight;

                vertices[vIndex] = new Vector3(posX, finalY, posZ);
                uvs[vIndex] = new Vector2(percentX, percentZ);
                vIndex++;
            }
        }

        // =========================================================================
        // 2. LEVEL 5: MESH BUILDER (KONVERSI SURFACING MENJADI TRIANGLE MESH)
        // =========================================================================
        int tIndex = 0;
        for (int z = 0; z < gridSizeZ; z++)
        {
            for (int x = 0; x < gridSizeX; x++)
            {
                int currentVert = z * (gridSizeX + 1) + x;
                int nextRowVert = (z + 1) * (gridSizeX + 1) + x;

                // Segitiga Pertama (Kiri-Bawah)
                triangles[tIndex++] = currentVert;
                triangles[tIndex++] = nextRowVert;
                triangles[tIndex++] = currentVert + 1;

                // Segitiga Kedua (Kanan-Atas)
                triangles[tIndex++] = currentVert + 1;
                triangles[tIndex++] = nextRowVert;
                triangles[tIndex++] = nextRowVert + 1;
            }
        }

        // Terapkan data ke Mesh Unity
        mountainMesh.vertices = vertices;
        mountainMesh.uv = uvs;
        mountainMesh.triangles = triangles;
        mountainMesh.RecalculateNormals(); // Kalkulasi arah pencahayaan dan shading
        mountainMesh.RecalculateBounds();
    }

    // Algoritma Fractional Brownian Motion (FBM) untuk menghasilkan tekstur batuan alami
    private float CalculateFBMHeight(float x, float z)
    {
        float totalHeight = 0f;
        float frequency = noiseScale;
        float amplitude = 1f;
        float maxAmplitude = 0f;

        for (int i = 0; i < octaves; i++)
        {
            float sampleX = (x + noiseOffset.x) * frequency;
            float sampleZ = (z + noiseOffset.y) * frequency;

            float perlinValue = Mathf.PerlinNoise(sampleX, sampleZ);
            totalHeight += perlinValue * amplitude;

            maxAmplitude += amplitude;
            amplitude *= persistence;
            frequency *= lacunarity;
        }

        return totalHeight / maxAmplitude; // Normalisasi nilai ke rentang 0 hingga 1
    }
}