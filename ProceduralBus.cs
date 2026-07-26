using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
[ExecuteAlways] // <-- Tambahkan baris ini agar berjalan langsung di Editor
public class ProceduralBus : MonoBehaviour
{
    private void OnEnable() // <-- Ganti Start() jadi OnEnable()
    {
        Mesh mesh = new Mesh();
        mesh.name = "Procedural Bus";

        // Titik Sudut Bus
        Vector3[] vertices = new Vector3[]
        {
            new Vector3(-0.8f, 0,  1.5f), new Vector3( 0.8f, 0,  1.5f),
            new Vector3( 0.8f, 1.2f, 1.5f), new Vector3(-0.8f, 1.2f, 1.5f),
            new Vector3(-0.8f, 0, -1.5f), new Vector3( 0.8f, 0, -1.5f),
            new Vector3( 0.8f, 1.2f, -1.5f), new Vector3(-0.8f, 1.2f, -1.5f)
        };

        int[] triangles = new int[]
        {
            0, 2, 1,  0, 3, 2, // Depan
            5, 6, 4,  6, 7, 4, // Belakang
            4, 3, 0,  4, 7, 3, // Kiri
            1, 2, 5,  2, 6, 5, // Kanan
            3, 6, 2,  3, 7, 6, // Atas
            4, 1, 5,  4, 0, 1  // Bawah
        };

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        GetComponent<MeshFilter>().mesh = mesh;
    }
}