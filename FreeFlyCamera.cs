using UnityEngine;

public class FreeFlyCamera : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 12f;
    public float shiftMultiplier = 2.5f; // Percepat gerakan saat menekan Shift

    [Header("Look Settings")]
    public float mouseSensitivity = 2.5f;

    private float yaw = 0f;
    private float pitch = 0f;

    private void OnEnable()
    {
        // Ambil rotasi awal kamera saat skrip diaktifkan
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }

    private void Update()
    {
        // 1. ROTASI KAMERA (Mouse Look saat Klik Kanan)
        if (Input.GetMouseButton(1))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, -89f, 89f); // Batasi pandangan atas/bawah

            transform.eulerAngles = new Vector3(pitch, yaw, 0f);
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // 2. PERGERAKAN KAMERA (WASD + Q/E)
        float currentSpeed = moveSpeed * (Input.GetKey(KeyCode.LeftShift) ? shiftMultiplier : 1f);

        float moveHorizontal = Input.GetAxis("Horizontal"); // Key A / D
        float moveVertical = Input.GetAxis("Vertical");     // Key W / S

        float moveUp = 0f;
        if (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.Space)) moveUp = 1f;       // Naik
        if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.LeftControl)) moveUp = -1f; // Turun

        Vector3 moveDirection = (transform.forward * moveVertical) +
                                (transform.right * moveHorizontal) +
                                (Vector3.up * moveUp);

        transform.position += moveDirection * currentSpeed * Time.deltaTime;
    }

    private void OnDisable()
    {
        // Kembalikan kursor mouse saat mode ini dinonaktifkan
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}