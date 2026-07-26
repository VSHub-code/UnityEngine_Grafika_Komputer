using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Matahari & Pencahayaan")]
    public Light sunLight;                  // Masukkan Directional Light utama di sini
    public float dayDurationInSeconds = 60f; // Durasi 1 siklus penuh (60 detik)

    [Header("Status Waktu (0.0 - 1.0)")]
    [Range(0f, 1f)] public float timeOfDay = 0.25f; // 0.25 = Terbit, 0.5 = Siang, 0.75 = Terbenam, 0.0 = Malam

    [Header("Variasi Warna Langit & Cahaya")]
    public Gradient sunColorGradient;       // Warna sinar matahari (Oranye saat fajar, Putih saat siang)
    public Gradient ambientColorGradient;   // Warna bayangan lingkungan

    // Property statis untuk dicek oleh skrip lain (misal: Lampu Bus)
    public static bool IsNight { get; private set; }

    private void Update()
    {
        // 1. Jalankan waktu
        timeOfDay += (Time.deltaTime / dayDurationInSeconds);
        if (timeOfDay >= 1f) timeOfDay %= 1f;

        // 2. Hitung Sudut Rotasi Matahari (360 Derajat)
        float sunAngle = (timeOfDay * 360f) - 90f; // -90 offset agar 0.25 pas saat fajar
        if (sunLight != null)
        {
            sunLight.transform.rotation = Quaternion.Euler(sunAngle, 170f, 0f);

            // Ubah warna matahari berdasarkan Waktu
            if (sunColorGradient != null && sunColorGradient.colorKeys.Length > 0)
            {
                sunLight.color = sunColorGradient.Evaluate(timeOfDay);
            }

            // Redupkan intensitas saat matahari di bawah horison
            float sunHeight = Vector3.Dot(sunLight.transform.forward, Vector3.down);
            sunLight.intensity = Mathf.Clamp01(sunHeight) * 1.2f;
        }

        // 3. Ubah Warna Cahaya Lingkungan (Ambient Light)
        if (ambientColorGradient != null && ambientColorGradient.colorKeys.Length > 0)
        {
            RenderSettings.ambientLight = ambientColorGradient.Evaluate(timeOfDay);
        }

        // 4. Deteksi Waktu Malam (Antara jam 19:00 - 05:00 / t < 0.2 atau t > 0.75)
        IsNight = (timeOfDay < 0.2f || timeOfDay > 0.75f);
    }
}