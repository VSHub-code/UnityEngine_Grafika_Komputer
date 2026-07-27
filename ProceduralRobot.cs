using UnityEngine;

[ExecuteAlways]
public class ProceduralRobot : MonoBehaviour
{
    [Header("Control Points Jalan (Level 3)")]
    public Transform p0;
    public Transform p1;
    public Transform p2;
    public Transform p3;

    [Header("Posisi Diam di Pinggir Jalan")]
    [Range(0f, 1f)] public float tPosition = 0.35f; // Titik keberadaan robot di sepanjang jalan
    public float sidewalkOffset = -2.6f;             // Jarak ke trotoar (- Kiri, + Kanan)
    public float heightOffset = 0.2f;               // Ketinggian dari atas jalan

    [Header("Animasi Tangan Naik-Turun")]
    public float armSpeed = 4f;            // Kecepatan ayunan
    public float minArmAngle = -10f;       // Sudut terendah (tangan ke bawah)
    public float maxArmAngle = 80f;        // Sudut tertinggi (tangan ke atas)

    [Header("Warna Robot")]
    public Color bodyColor = new Color(0.7f, 0.75f, 0.8f); // Abu-abu metalik
    public Color eyeColor = Color.cyan;                     // Warna lampu mata (Cyan)

    private Transform rightArmPivot;

    private void OnEnable()
    {
        CleanUpOldRobot();
        BuildRobot();
        UpdatePositionOnRoad();
    }

    private void Update()
    {
        UpdatePositionOnRoad();
        AnimateArm();
    }

    // Membersihkan duplikat objek di Editor
    private void CleanUpOldRobot()
    {
        while (transform.childCount > 0)
        {
            DestroyImmediate(transform.GetChild(0).gameObject);
        }
    }

    // --- 1. PROSEDURAL MESH BUILDER ROBOT 3D ---
    private void BuildRobot()
    {
        Material metalMat = new Material(Shader.Find("Standard"));
        metalMat.color = bodyColor;
        metalMat.SetFloat("_Metallic", 0.8f);
        metalMat.SetFloat("_Glossiness", 0.6f);

        Material eyeMat = new Material(Shader.Find("Standard"));
        eyeMat.color = eyeColor;

        // Badan Utama (Torso)
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "RobotBody";
        body.transform.SetParent(transform, false);
        body.transform.localScale = new Vector3(0.5f, 0.7f, 0.35f);
        body.transform.localPosition = new Vector3(0, 0.65f, 0);
        body.GetComponent<Renderer>().sharedMaterial = metalMat;

        // Kepala (Head)
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Cube);
        head.name = "RobotHead";
        head.transform.SetParent(transform, false);
        head.transform.localScale = new Vector3(0.35f, 0.35f, 0.35f);
        head.transform.localPosition = new Vector3(0, 1.2f, 0);
        head.GetComponent<Renderer>().sharedMaterial = metalMat;

        // Lampu Mata Kiri & Kanan
        CreatePart("EyeL", head.transform, new Vector3(-0.09f, 0.05f, 0.18f), new Vector3(0.08f, 0.08f, 0.05f), eyeMat);
        CreatePart("EyeR", head.transform, new Vector3( 0.09f, 0.05f, 0.18f), new Vector3(0.08f, 0.08f, 0.05f), eyeMat);

        // Kaki Kiri & Kanan
        CreatePart("LegL", transform, new Vector3(-0.15f, 0.15f, 0), new Vector3(0.15f, 0.3f, 0.18f), metalMat);
        CreatePart("LegR", transform, new Vector3( 0.15f, 0.15f, 0), new Vector3(0.15f, 0.3f, 0.18f), metalMat);

        // Tangan Kiri (Diam di samping)
        CreatePart("ArmLeft", transform, new Vector3(-0.35f, 0.65f, 0), new Vector3(0.12f, 0.5f, 0.12f), metalMat);

        // Sendi Bahu Tangan Kanan (Pivot untuk Animasi Naik-Turun)
        GameObject pivot = new GameObject("RightArmPivot");
        pivot.transform.SetParent(transform, false);
        pivot.transform.localPosition = new Vector3(0.35f, 0.85f, 0); // Bahu kanan
        rightArmPivot = pivot.transform;

        // Tangan Kanan (Bergerak)
        GameObject rightArm = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rightArm.name = "ArmRight";
        rightArm.transform.SetParent(rightArmPivot, false);
        rightArm.transform.localScale = new Vector3(0.12f, 0.5f, 0.12f);
        rightArm.transform.localPosition = new Vector3(0, -0.25f, 0); // Offset titik putar ke atas bahu
        rightArm.GetComponent<Renderer>().sharedMaterial = metalMat;
    }

    private void CreatePart(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = pos;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = mat;
    }

    // --- 2. PENEMPATAN DI PINGGIR JALAN (BÉZIER OFFSET) ---
    private void UpdatePositionOnRoad()
    {
        if (p0 == null || p1 == null || p2 == null || p3 == null) return;

        // Hitung koordinat B(t) dan Tangent
        Vector3 centerPos = GetCubicBezierPoint(p0.position, p1.position, p2.position, p3.position, tPosition);
        Vector3 tangent = GetCubicBezierTangent(p0.position, p1.position, p2.position, p3.position, tPosition).normalized;

        Vector3 right = Vector3.Cross(Vector3.up, tangent).normalized;
        if (right == Vector3.zero) right = Vector3.right;

        // Geser robot ke trotoar
        Vector3 finalPos = centerPos + (right * sidewalkOffset) + (Vector3.up * heightOffset);
        transform.position = finalPos;

        // Putar Robot agar menghadap ke arah badan jalan raya
        Vector3 faceDirection = (sidewalkOffset < 0) ? right : -right;
        if (faceDirection != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(faceDirection, Vector3.up);
        }
    }

    // --- 3. ANIMASI TANGAN NAIK TURUN (GELOMBANG SINUS) ---
    private void AnimateArm()
    {
        if (rightArmPivot == null) return;

        // Gunakan realtimeSinceStartup agar animasi bergerak terus meski di jendela Scene/Editor
        float timeVal = Application.isPlaying ? Time.time : Time.realtimeSinceStartup;

        // Hitung siklus gelombang 0 hingga 1
        float tAnim = (Mathf.Sin(timeVal * armSpeed) + 1f) * 0.5f; 
        float armAngle = Mathf.Lerp(minArmAngle, maxArmAngle, tAnim);

        // Putar sendi bahu pada sumbu Z (melambaikan tangan ke samping atas)
        rightArmPivot.localRotation = Quaternion.Euler(0, 0, -armAngle);
    }

    // Matematika Kurva Bézier Kubik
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

    private Vector3 GetCubicBezierTangent(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float u = 1 - t;
        return 3 * u * u * (p1 - p0) +
               6 * u * t * (p2 - p1) +
               3 * t * t * (p3 - p2);
    }
}