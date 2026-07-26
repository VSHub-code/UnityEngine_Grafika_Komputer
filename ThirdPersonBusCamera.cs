using UnityEngine;

public class ThirdPersonBusCamera : MonoBehaviour
{
    [Header("Target (Bus)")]
    public Transform target; // Masukkan GameObject Bus di sini

    [Header("Posisi & Jarak Kamera")]
    public float distance = 8.0f;       // Jarak belakang kamera dari Bus
    public float height = 3.5f;         // Ketinggian kamera di atas Bus
    public float smoothTime = 0.15f;    // Waktu kehalusan pergerakan (semakin kecil semakin menempel)

    [Header("Rotasi & Titik Pandang")]
    public float rotationSmoothSpeed = 5.0f; // Kecepatan kehalusan rotasi kamera
    public float lookAtHeightOffset = 1.2f;  // Offset titik pandang di atas bus (fokus ke kap/atap)

    private Vector3 currentVelocity; // Variabel internal untuk Vector3.SmoothDamp

    // LateUpdate dipanggil SETELAH Update() Bus selesai dijalankan
    private void LateUpdate()
    {
        if (target == null) return;

        // 1. Hitung Posisi Ideal Kamera (Di Belakang dan Di Atas Bus secara Lokal)
        Vector3 desiredPosition = target.position 
            - (target.forward * distance) 
            + (Vector3.up * height);

        // 2. Pergerakan Posisi Halus (SmoothDamp)
        transform.position = Vector3.SmoothDamp(
            transform.position, 
            desiredPosition, 
            ref currentVelocity, 
            smoothTime
        );

        // 3. Hitung Arah Pandang Kamera ke Bus
        Vector3 targetLookAtPos = target.position + (Vector3.up * lookAtHeightOffset);
        Vector3 directionToTarget = targetLookAtPos - transform.position;

        if (directionToTarget != Vector3.zero)
        {
            // Rotasi ideal menghadap ke titik fokus Bus
            Quaternion desiredRotation = Quaternion.LookRotation(directionToTarget, Vector3.up);

            // 4. Pergerakan Rotasi Halus (Slerp)
            transform.rotation = Quaternion.Slerp(
                transform.rotation, 
                desiredRotation, 
                rotationSmoothSpeed * Time.deltaTime
            );
        }
    }
}