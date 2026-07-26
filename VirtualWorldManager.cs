using UnityEngine;

public class VirtualWorldManager : MonoBehaviour
{
    [Header("Referensi Komponen Prosedural")]
    public ProceduralMountain mountain;
    public ProceduralBridge bridge;
    public BezierRoadWithSidewalks road;
    public BezierBusFollower busFollower;

    private void Awake()
    {
        BuildVirtualWorld();
    }

    [ContextMenu("Rebuild World")]
    public void BuildVirtualWorld()
    {
        // 1. Generate Gunung terlebih dahulu sebagai dasar alam
        if (mountain != null) mountain.GenerateMountain();

        // 2. Generate Jembatan melintasi lembah
        if (bridge != null) bridge.GenerateBridge();

        // 3. Generate Jalan Raya yang menyambung ke jembatan
        if (road != null) road.GenerateRoad();

        Debug.Log("🏆 Virtual World Berhasil Diintegrasikan!");
    }
}