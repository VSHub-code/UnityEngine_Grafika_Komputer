using UnityEngine;

[ExecuteAlways] // <-- Tambahkan ini agar berjalan di Editor
public class ProceduralCat : MonoBehaviour
{
    [Header("Pengaturan Warna Kucing")]
    public Color catColor = new Color(0.9f, 0.5f, 0.1f);
    public Color earColor = new Color(0.2f, 0.2f, 0.2f);

    [Header("Pengaturan Animasi Jalan")]
    public float walkSpeed = 8f;
    public float legSwingAngle = 30f;
    public float tailWagSpeed = 4f;

    private Transform legFrontLeft, legFrontRight;
    private Transform legBackLeft, legBackRight;
    private Transform tail;

    private void OnEnable() // <-- Ganti Start() menjadi OnEnable()
    {
        CleanUpOldCat();    // <-- Bersihkan duplikat sebelum membuat baru
        BuildProceduralCat();
    }

    private void Update()
    {
        // Animasi hanya berjalan saat Play Mode agar Editor tidak berat
        if (Application.isPlaying)
        {
            AnimateWalk();
        }
    }

    // Mencegah penumpukan objek berulang kali di Editor
    private void CleanUpOldCat()
    {
        while (transform.childCount > 0)
        {
            DestroyImmediate(transform.GetChild(0).gameObject);
        }
    }

    // --- MEMBANGUN STRUKTUR KUCING 3D ---
    private void BuildProceduralCat()
    {
        Material catMat = new Material(Shader.Find("Standard"));
        catMat.color = catColor;

        Material earMat = new Material(Shader.Find("Standard"));
        earMat.color = earColor;

        // 1. Badan
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "CatBody";
        body.transform.SetParent(transform, false);
        body.transform.localScale = new Vector3(0.3f, 0.3f, 0.6f);
        body.transform.localPosition = new Vector3(0, 0.25f, 0);
        body.GetComponent<Renderer>().sharedMaterial = catMat;

        // 2. Kepala
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Cube);
        head.name = "CatHead";
        head.transform.SetParent(transform, false);
        head.transform.localScale = new Vector3(0.28f, 0.25f, 0.25f);
        head.transform.localPosition = new Vector3(0, 0.42f, 0.35f);
        head.GetComponent<Renderer>().sharedMaterial = catMat;

        // 3. Telinga Kiri & Kanan
        CreateEar("EarLeft", head.transform, new Vector3(-0.08f, 0.15f, 0f), earMat);
        CreateEar("EarRight", head.transform, new Vector3(0.08f, 0.15f, 0f), earMat);

        // 4. Kaki-Kaki
        legFrontLeft  = CreateLeg("LegFL", new Vector3(-0.12f, 0.18f,  0.22f), catMat);
        legFrontRight = CreateLeg("LegFR", new Vector3( 0.12f, 0.18f,  0.22f), catMat);
        legBackLeft   = CreateLeg("LegBL", new Vector3(-0.12f, 0.18f, -0.22f), catMat);
        legBackRight  = CreateLeg("LegBR", new Vector3( 0.12f, 0.18f, -0.22f), catMat);

        // 5. Ekor
        GameObject tailObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tailObj.name = "CatTail";
        tailObj.transform.SetParent(transform, false);
        tailObj.transform.localScale = new Vector3(0.06f, 0.06f, 0.35f);
        tailObj.transform.localPosition = new Vector3(0, 0.35f, -0.45f);
        tailObj.transform.localRotation = Quaternion.Euler(25f, 0, 0);
        tailObj.GetComponent<Renderer>().sharedMaterial = catMat;
        tail = tailObj.transform;
    }

    private Transform CreateLeg(string name, Vector3 pos, Material mat)
    {
        GameObject pivot = new GameObject(name);
        pivot.transform.SetParent(transform, false);
        pivot.transform.localPosition = pos;

        GameObject legMesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
        legMesh.transform.SetParent(pivot.transform, false);
        legMesh.transform.localScale = new Vector3(0.08f, 0.2f, 0.08f);
        legMesh.transform.localPosition = new Vector3(0, -0.1f, 0);
        legMesh.GetComponent<Renderer>().sharedMaterial = mat;

        return pivot.transform;
    }

    private void CreateEar(string name, Transform parent, Vector3 pos, Material mat)
    {
        GameObject ear = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ear.name = name;
        ear.transform.SetParent(parent, false);
        ear.transform.localScale = new Vector3(0.06f, 0.08f, 0.06f);
        ear.transform.localPosition = pos;
        ear.GetComponent<Renderer>().sharedMaterial = mat;
    }

    private void AnimateWalk()
    {
        float swing = Mathf.Sin(Time.time * walkSpeed) * legSwingAngle;

        if (legFrontLeft)  legFrontLeft.localRotation  = Quaternion.Euler(swing, 0, 0);
        if (legFrontRight) legFrontRight.localRotation = Quaternion.Euler(-swing, 0, 0);
        if (legBackLeft)   legBackLeft.localRotation   = Quaternion.Euler(-swing, 0, 0);
        if (legBackRight)  legBackRight.localRotation  = Quaternion.Euler(swing, 0, 0);

        if (tail)
        {
            float tailWag = Mathf.Sin(Time.time * tailWagSpeed) * 15f;
            tail.localRotation = Quaternion.Euler(25f, tailWag, 0);
        }
    }
}