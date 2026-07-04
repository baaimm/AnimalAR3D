using UnityEngine;
using UnityEngine.UI;

public class PanelInfoMenu : PanelSimple
{
    // Menyimpan data hewan yang sedang ditampilkan
    private SOAnimal soAnimal;

    [Space]
    // Gambar tombol untuk mengatur BGM (musik latar)
    [SerializeField] Image imgBtnBgm;

    [Space]
    // Sprite/gambar untuk ikon BGM dalam keadaan mute (diam)
    [SerializeField] Sprite spriteMuteBGM;
    // Sprite/gambar untuk ikon BGM dalam keadaan unmute (berbunyi)
    [SerializeField] Sprite spriteUnmuteBGM;

    [Header("Reference")]
    // Panel detail informasi hewan
    private PanelInfoDetail panelInfoDetail;
    // Pengelola audio/musik dan suara
    private AudioManager audioManager;

    // Fungsi yang dijalankan saat script pertama kali aktif
    private void Awake()
    {
        // Mengambil komponen PanelInfoDetail pada objek yang sama
        panelInfoDetail = GetComponent<PanelInfoDetail>();
        // Mengambil instance AudioManager yang sedang aktif
        audioManager = AudioManager.Instance;
    }

    // Mengatur panel ini untuk menampilkan data hewan tertentu
    public void Setup(SOAnimal _soAnimal)
    {
        soAnimal = _soAnimal;
        // Membuka panel
        Open();
    }

    // Menampilkan informasi makanan hewan
    public void BtnMakanan()
    {
        panelInfoDetail.Setup(soAnimal, EnumInfo.Makanan);
    }

    // Menampilkan informasi umum tentang hewan
    public void BtnInformasi()
    {
        panelInfoDetail.Setup(soAnimal, EnumInfo.Informasi);
    }

    // Menampilkan informasi suara hewan
    public void BtnSuara()
    {
        panelInfoDetail.Setup(soAnimal, EnumInfo.Suara);
    }

    // Mengaktifkan/mematikan suara BGM dan mengubah ikon tombol
    public void BtnUnMuteBGM()
    {
        audioManager.UnMuteBGM();
        // Mengganti gambar tombol sesuai status mute BGM
        imgBtnBgm.sprite = audioManager.BoolBGMMute ? spriteMuteBGM : spriteUnmuteBGM;
    }

    // Menghapus data hewan jika sama dengan yang sedang ditampilkan, lalu menutup panel
    public void ResetData(SOAnimal _soAnimal)
    {
        if (soAnimal == _soAnimal)
        {
            soAnimal = null;
            BtnClose();
        }
    }
}
