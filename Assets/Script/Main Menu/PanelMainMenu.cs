using UnityEngine;
using UnityEngine.SceneManagement;

public class PanelMainMenu : PanelSimple
{
    [Header("Reference")]
    // Menyimpan referensi ke panel kredit yang akan ditampilkan saat tombol kredit ditekan
    private PanelCredit panelCredit;

    // Fungsi yang dijalankan saat script pertama kali aktif, untuk mengambil referensi komponen yang dibutuhkan
    private void Awake()
    {
        panelCredit = GetComponent<PanelCredit>();
    }

    // Fungsi yang dijalankan saat tombol "Play" ditekan, untuk memulai permainan
    public void BtnPlay()
    {
        // Jika musik latar tidak dimatikan, maka aktifkan kembali musik latar
        if (!AudioManager.Instance.BoolBGMMute)
            AudioManager.Instance.UnMuteBGM();

        // Pindah ke scene permainan utama
        SceneManager.LoadScene("AR");
    }

    // Fungsi yang dijalankan saat tombol "Credit" ditekan, untuk menampilkan panel kredit
    public void BtnCredit()
    {
        panelCredit.Open();
    }

    // Fungsi yang dijalankan saat tombol "Quit" ditekan, untuk keluar dari aplikasi
    public void BtnQuit()
    {
        Application.Quit();
    }
}
