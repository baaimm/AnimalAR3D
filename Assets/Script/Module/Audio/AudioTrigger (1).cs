using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AudioTrigger : MonoBehaviour
{
    [SerializeField] AudioClip audioClip; // Klip suara yang akan diputar

    [Space]
    [SerializeField] bool boolOnEnable; // Jika true, suara diputar saat objek aktif
    [SerializeField] float fltDelayOnEnable = .2f; // Waktu tunda sebelum suara diputar saat objek aktif

    // Fungsi yang dijalankan saat objek pertama kali dibuat
    private void Awake()
    {
        if (boolOnEnable)
            return;

        TryGetComponent(out Button btn); // Mencari komponen Button pada objek ini

        if (btn)
            btn.onClick.AddListener(PlayAudio); // Menambahkan fungsi PlayAudio saat tombol diklik
    }

    // Fungsi untuk memutar suara yang sudah diset di audioClip
    public void PlayAudio()
    {
        AudioManager.Instance.SetSFX(audioClip);
    }

    // Fungsi untuk mengganti klip suara lalu memutarnya
    public void PlayAudio(AudioClip _audioClip)
    {
        audioClip = _audioClip;

        PlayAudio();
    }

    // Fungsi untuk menunggu beberapa detik sebelum memutar suara
    private IEnumerator CoroutineDelay()
    {
        yield return new WaitForSeconds(fltDelayOnEnable);

        PlayAudio();
    }

    // Fungsi yang dijalankan saat objek diaktifkan
    private void OnEnable()
    {
        if (boolOnEnable)
            StartCoroutine(CoroutineDelay()); // Memulai proses tunda sebelum memutar suara
    }
}
