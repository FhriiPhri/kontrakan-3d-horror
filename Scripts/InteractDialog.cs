using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

public class InteractDialog : MonoBehaviour, IInteractable
{
    public GameObject dialog;
    public LocalizedString localizedText;
    private bool hasInteracted = false;

    private void Start()
    {
        // Event listener untuk mengganti teks saat bahasa berubah
        localizedText.StringChanged += UpdateText;
    }

    private void OnDestroy()
    {
        // Hapus listener agar tidak menyebabkan memory leak
        localizedText.StringChanged -= UpdateText;
    }

    public void Interact()
    {
        dialog.SetActive(true);

        hasInteracted = true; // Tandai bahwa interaksi telah terjadi
    }

    public string GetInteractText()
    {
        if (hasInteracted)
        {
            return ""; // Kosongkan teks setelah interaksi
        }
        
        string translatedText = localizedText.GetLocalizedString();
        return string.IsNullOrEmpty(translatedText) ? "" : "[E] " + translatedText;
    }

    private void UpdateText(string newText)
    {
        Debug.Log("Teks telah diperbarui: " + newText);
    }
}