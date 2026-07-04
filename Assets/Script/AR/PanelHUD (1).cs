using UnityEngine;
using UnityEngine.SceneManagement;

public class PanelHUD : MonoBehaviour
{
    [Header("Reference")]
    // audioManager: Menyimpan referensi ke AudioManager untuk mengatur suara di game
    private AudioManager audioManager;

    // Awake: Fungsi yang otomatis dijalankan saat objek ini dibuat, digunakan untuk mengambil referensi AudioManager
    private void Awake()
    {
        audioManager = AudioManager.Instance;
    }

    // BtnMainMenu: Fungsi yang dipanggil saat tombol "Main Menu" ditekan
    // Jika musik latar (BGM) sedang dimatikan, maka akan dinyalakan kembali sebelum pindah ke menu utama
    public void BtnMainMenu()
    {
        if (audioManager.BoolBGMMute)
            AudioManager.Instance.UnMuteBGM();

        SceneManager.LoadScene("Main Menu");
    }
}
