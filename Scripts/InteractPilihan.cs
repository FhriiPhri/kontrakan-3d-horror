using System;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using Cinemachine;

public class InteractPilihan : MonoBehaviour, IInteractable
{
    public InteractionManager interact;
    public LocalizedString localizedText;
    public CinemachineImpulseSource impulseSource;

    private bool hasInteracted = false; // Tambahkan flag untuk mengecek apakah sudah berinteraksi

    private void Start()
    {
        localizedText.StringChanged += UpdateText;
    }

    private void OnDestroy()
    {
        localizedText.StringChanged -= UpdateText;
    }

    public void Interact()
    {
        if (impulseSource != null)
        {
            impulseSource.GenerateImpulse();
        }

        interact.Pilihan();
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