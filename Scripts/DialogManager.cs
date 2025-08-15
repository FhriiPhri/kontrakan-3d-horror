using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System;

public class DialogManager : MonoBehaviour
{
    public static DialogManager instance;

    [Header("Ngatur Dialog")]
    [SerializeField] private TextMeshProUGUI textDialog;
    [SerializeField] private List<LocalizedString> listDialog;
    [SerializeField] private float autoPlayDelay = 2.5f;
    [SerializeField] private float durasiEfekKetikan = 0.03f;
    
    [Header("Audio")]
    public AudioSource audioTeksnya;

    public InteractionManager interactionManager;
    public GameObject panelPilihan;
    public GameObject dialog;

    private int currentIndex = 0;
    private bool isAutoPlaying = false;
    private bool isTyping = false;

    private void Awake()
    {
        if (instance == null)
            instance = this;
    }

    private void Start()
    {
        StartDialog();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.N) && !isTyping)
        {
            ShowNextDialog();
        }
    }

    public void StartDialog()
    {
        currentIndex = 0;
        ShowNextDialog();
    }

    public void ShowNextDialog()
    {
        if (currentIndex < listDialog.Count)
        {
            StartCoroutine(DisplayDialog(listDialog[currentIndex]));
            currentIndex++;
        }
        else
        {
            Debug.Log("Semua dialog selesai!");
            textDialog.text = "";
            
    
            interactionManager.Pilihan();
        }
    }

    private IEnumerator DisplayDialog(LocalizedString localizedText)
    {
        localizedText.StringChanged += (text) =>
        {
            StopAllCoroutines();
            StartCoroutine(TypeEffect(text));
        };
        localizedText.RefreshString();

        yield return new WaitForSeconds(autoPlayDelay);

        if (isAutoPlaying)
        {
            ShowNextDialog();
        }
    }

    private IEnumerator TypeEffect(string text)
    {
        isTyping = true;
        textDialog.text = "";
        audioTeksnya.Play();
        foreach (char letter in text.ToCharArray())
        {
            textDialog.text += letter;
            yield return new WaitForSeconds(durasiEfekKetikan);
        }
        isTyping = false;
        audioTeksnya.Stop();
    }

    public void ToggleAutoPlay(bool status)
    {
        isAutoPlaying = status;
        if (isAutoPlaying) ShowNextDialog();
    }
}