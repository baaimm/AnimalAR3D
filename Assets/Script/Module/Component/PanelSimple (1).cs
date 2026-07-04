using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelSimple : MonoBehaviour
{
    // Objek panel yang akan ditampilkan atau disembunyikan
    [SerializeField] protected GameObject goPanel;

    [Space]
    // Panel sebelumnya yang bisa dibuka kembali saat panel ini ditutup
    [SerializeField] protected PanelSimple panelPrev;

    [Space]
    // Nama animasi saat panel dibuka
    [SerializeField] string strTweenOpen = "Panel - Open";
    // Nama animasi saat panel ditutup
    [SerializeField] string strTweenClose = "Panel - Close";

    [Header("Reference")]
    // Komponen animasi untuk panel
    [SerializeField] DOTweenAnimation doTweenPanel;

    // Fungsi untuk membuka panel dan menjalankan animasi buka jika ada
    public virtual void Open()
    {
        goPanel.SetActive(true);

        if (doTweenPanel)
            doTweenPanel.DORestartById(strTweenOpen);
    }

    // Fungsi untuk menutup panel dengan animasi
    public virtual void Close()
    {
        StopAllCoroutines();
        StartCoroutine(CoroutineClose());
    }

    // Fungsi yang dipanggil saat tombol tutup ditekan
    public void BtnClose()
    {
        Close();

        if (panelPrev)
            panelPrev.Open();
    }

    // Coroutine untuk menjalankan animasi tutup lalu menyembunyikan panel
    private IEnumerator CoroutineClose()
    {
        if (doTweenPanel)
        {
            doTweenPanel.DORestartById(strTweenClose);

            yield return new WaitForSeconds(doTweenPanel.duration);
        }

        goPanel.SetActive(false);
    }
}
