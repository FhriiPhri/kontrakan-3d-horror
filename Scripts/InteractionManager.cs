using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    public GameObject panelPilihan;
    public Animator tandaTanyaAnim;
    public Animator gerakJudulnya;
    public AudioSource jantungAudio;
    public AudioClip clip;
    public GameObject goEndingTanya;
    public GameObject goEndingMasuk;

    private bool isPilihanActive = false; // Tambahkan flag untuk status pilihan

    void Update()
    {
        if (isPilihanActive) 
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else 
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void Pilihan()
    {
        Debug.Log("Pilihan dipilih!");
        panelPilihan.SetActive(true); // Munculkan UI Pilihan
        tandaTanyaAnim.SetBool("isActive", true);
        gerakJudulnya.SetBool("gerak", true);

        if (!jantungAudio.isPlaying) // Cek apakah sudah diputar, biar gak numpuk
        {
            jantungAudio.Play();
        }

        isPilihanActive = true; // Aktifkan pilihan, cursor jadi bebas
    }

    public void PilihAmbil()
    {
        Debug.Log("Ambil dipilih!");
        goEndingTanya.SetActive(true);
        TutupPilihan();
    }

    public void PilihJangan()
    {
        Debug.Log("Jangan dipilih!");
        goEndingMasuk.SetActive(true);
        TutupPilihan();
    }

    public void TutupPilihan()
    {
        panelPilihan.SetActive(false);
        tandaTanyaAnim.SetBool("isActive", false); // Matikan animasi
        gerakJudulnya.SetBool("gerak", false); // Matikan animasi
        jantungAudio.Stop();
        isPilihanActive = false;
    }
}