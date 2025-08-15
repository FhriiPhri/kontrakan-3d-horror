using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using TMPro;

public class ModifyTextMeshPro : MonoBehaviour
{
    public LocalizedString localizedString; // Ambil teks dari Localization Tables
    public TMP_Text textMeshPro; // Reference ke TextMeshPro UI

    private void Start()
    {
        if (textMeshPro == null)
        {
            textMeshPro = GetComponent<TMP_Text>(); // Coba ambil komponen jika belum di-assign
        }

        if (localizedString != null)
        {
            localizedString.StringChanged += UpdateText; // Event listener untuk update teks saat bahasa berubah
        }
    }

    private void OnDestroy()
    {
        if (localizedString != null)
        {
            localizedString.StringChanged -= UpdateText; // Hapus listener agar tidak menyebabkan memory leak
        }
    }

    private void UpdateText(string newText)
    {
        if (textMeshPro != null)
        {
            textMeshPro.text = newText; // Update teks di TMPro
        }
    }
}