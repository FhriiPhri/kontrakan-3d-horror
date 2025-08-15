using UnityEngine;

public class SmoothSpotlightFollow : MonoBehaviour
{
    public Transform cameraTransform; // Transform kamera utama
    public Light flashlight; // Komponen Light
    public float rotationSpeed = 5f; // Kecepatan rotasi smooth

    private float currentX;
    private float currentY;

    void Start()
    {
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main != null ? Camera.main.transform : null;
        }
        if (flashlight == null)
        {
            flashlight = GetComponent<Light>();
        }

        if (cameraTransform == null)
        {
            Debug.LogError("Kamera tidak ditemukan! Pastikan Cinemachine Virtual Camera atau Main Camera ada.");
            enabled = false;
        }

        // Ambil rotasi awal kamera
        currentX = cameraTransform.eulerAngles.x;
        currentY = cameraTransform.eulerAngles.y;
    }

    void Update()
    {
        if (cameraTransform == null) return;

        // Ambil target rotasi dari kamera
        float targetX = cameraTransform.eulerAngles.x;
        float targetY = cameraTransform.eulerAngles.y;

        // Smooth rotasi X dan Y secara terpisah
        currentX = Mathf.LerpAngle(currentX, targetX, Time.deltaTime * rotationSpeed);
        currentY = Mathf.LerpAngle(currentY, targetY, Time.deltaTime * rotationSpeed);

        // Terapkan ke rotasi senter
        transform.rotation = Quaternion.Euler(currentX, currentY, 0);
    }
}