using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class LanguageManager : MonoBehaviour
{
    public TMP_Dropdown languageDropdown;  // Dropdown untuk memilih bahasa
    public Locale[] availableLocales;  // Daftar locale yang tersedia

    void Start()
    {
        // Isi dropdown dengan nama bahasa yang lebih rapi
        languageDropdown.ClearOptions();
        languageDropdown.AddOptions(GetLanguageNames());

        // Set event listener untuk memilih bahasa
        languageDropdown.onValueChanged.AddListener(OnLanguageSelected);

        // Set default locale sesuai bahasa yang dipilih sebelumnya
        string savedLanguage = PlayerPrefs.GetString("SelectedLanguage", "id"); // Default Indonesia
        SetLocale(savedLanguage);

        // Tentukan posisi dropdown ke bahasa yang disimpan
        languageDropdown.value = GetLanguageIndex(savedLanguage);
    }

    // Mendapatkan nama bahasa untuk ditampilkan di dropdown
    private System.Collections.Generic.List<string> GetLanguageNames()
    {
        System.Collections.Generic.List<string> languageNames = new System.Collections.Generic.List<string>();
        foreach (var locale in availableLocales)
        {
            string displayName = GetDisplayNameForLocale(locale);
            languageNames.Add(displayName);
        }
        return languageNames;
    }

    // Mendapatkan nama display untuk setiap locale
    private string GetDisplayNameForLocale(Locale locale)
    {
        if (locale.Identifier.Code == "en")
            return "English";
        if (locale.Identifier.Code == "es")
            return "Spanyol";
        else if (locale.Identifier.Code == "id")
            return "Indonesia";
        // Tambahkan bahasa lain jika perlu
        else
            return locale.LocaleName;
    }

    // Fungsi yang dipanggil ketika pemain memilih bahasa
    private void OnLanguageSelected(int index)
    {
        string selectedLanguageCode = availableLocales[index].Identifier.Code;
        SetLocale(selectedLanguageCode);

        // Simpan pilihan bahasa pemain
        PlayerPrefs.SetString("SelectedLanguage", selectedLanguageCode);
        PlayerPrefs.Save();
    }

    // Set locale berdasarkan kode bahasa
    private void SetLocale(string languageCode)
    {
        Locale selectedLocale = GetLocaleByCode(languageCode);
        if (selectedLocale != null)
        {
            LocalizationSettings.SelectedLocale = selectedLocale;
        }
    }

    // Mendapatkan Locale berdasarkan kode bahasa
    private Locale GetLocaleByCode(string code)
    {
        foreach (var locale in availableLocales)
        {
            if (locale.Identifier.Code == code)
            {
                return locale;
            }
        }
        return null;
    }

    // Mendapatkan index bahasa yang dipilih berdasarkan kode bahasa
    private int GetLanguageIndex(string languageCode)
    {
        for (int i = 0; i < availableLocales.Length; i++)
        {
            if (availableLocales[i].Identifier.Code == languageCode)
            {
                return i;
            }
        }
        return 0; // Jika tidak ditemukan, default ke bahasa pertama
    }
}