using UnityEngine;

public class BusHeadlights : MonoBehaviour
{
    [Header("Komponen Spotlight Depan")]
    public Light leftHeadlight;   // Spotlight Kiri
    public Light rightHeadlight;  // Spotlight Kanan

    [Header("Pengaturan Kontrol")]
    public KeyCode toggleKey = KeyCode.L;      // Tombol manual ON/OFF
    public bool autoToggleWithNight = true;    // Opsi otomatis menyala saat malam

    private bool isLightsOn = false;

    private void Start()
    {
        SetHeadlights(false); // Bawaan mati saat awal game
    }

    private void Update()
    {
        // 1. Kontrol Manual via Keyboard (Tombol L)
        if (Input.GetKeyDown(toggleKey))
        {
            SetHeadlights(!isLightsOn);
        }
        // 2. Kontrol Otomatis Berdasarkan Sistem Siang-Malam
        else if (autoToggleWithNight)
        {
            if (DayNightCycle.IsNight && !isLightsOn)
            {
                SetHeadlights(true);
            }
            else if (!DayNightCycle.IsNight && isLightsOn)
            {
                SetHeadlights(false);
            }
        }
    }

    public void SetHeadlights(bool state)
    {
        isLightsOn = state;
        if (leftHeadlight != null) leftHeadlight.enabled = isLightsOn;
        if (rightHeadlight != null) rightHeadlight.enabled = isLightsOn;
    }
}