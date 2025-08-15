using UnityEngine;
using Cinemachine;

public class CameraShake : MonoBehaviour
{
    private CinemachineImpulseSource impulseSource;

    void Start()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();

        // Langsung aktifkan goyangan saat game mulai
        Invoke("Shake", 2f); // Delay 2 detik biar kelihatan
    }

    void Update()
    {
        // Tekan tombol "G" untuk tes goyangan kapan saja
        if (Input.GetKeyDown(KeyCode.G))
        {
            Shake();
        }
    }

    public void Shake()
    {
        if (impulseSource != null)
        {
            impulseSource.GenerateImpulse();
        }
        else
        {
            Debug.LogWarning("Impulse Source tidak ditemukan!");
        }
    }
}