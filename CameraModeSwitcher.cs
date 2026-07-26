using UnityEngine;

public class CameraModeSwitcher : MonoBehaviour
{
    [Header("Komponen Kamera")]
    public ThirdPersonBusCamera thirdPersonCamera;
    public FreeFlyCamera freeFlyCamera;

    [Header("Tombol Toggle")]
    public KeyCode toggleKey = KeyCode.C; // Tekan C untuk ganti mode

    [Header("Status Mode")]
    public bool isThirdPersonMode = true;

    private void Start()
    {
        // Terapkan mode awal saat game pertama kali dijalankan
        ApplyMode();
    }

    private void Update()
    {
        // Deteksi jika tombol toggle ditekan
        if (Input.GetKeyDown(toggleKey))
        {
            isThirdPersonMode = !isThirdPersonMode; // Balikkan status (true <-> false)
            ApplyMode();
        }
    }

    private void ApplyMode()
    {
        if (thirdPersonCamera != null) thirdPersonCamera.enabled = isThirdPersonMode;
        if (freeFlyCamera != null)     freeFlyCamera.enabled = !isThirdPersonMode;

        string activeModeName = isThirdPersonMode ? "Third Person Bus" : "Free Fly WASD";
        Debug.Log("Mode Kamera Berganti ke: " + activeModeName);
    }
}