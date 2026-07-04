using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PanelInfoDetail : PanelSimple
{
    [Space]
    [SerializeField] StructInfo[] arrStructInfo; // Kumpulan data ikon dan tipe info yang akan ditampilkan

    [Space]
    [SerializeField] Image imgIcon; // Gambar ikon yang akan ditampilkan di panel
    [SerializeField] Image imgBtnBgm; // Gambar tombol untuk mengatur suara latar (BGM)

    [Space]
    [SerializeField] Sprite spriteMuteBGM; // Gambar ikon saat BGM dimatikan
    [SerializeField] Sprite spriteUnmuteBGM; // Gambar ikon saat BGM dinyalakan

    [Space]
    [SerializeField] TMP_Text textDesc; // Teks deskripsi yang akan ditampilkan di panel

    private SOAnimal soAnimal; // Data hewan yang sedang ditampilkan

    private EnumInfo enumInfo; // Jenis info yang sedang dipilih (makanan, suara, dll)

    [Header("Reference")]
    private AudioTrigger audioTrigger; // Komponen untuk memutar suara
    private AudioManager audioManager; // Pengelola suara di aplikasi

    [System.Serializable]
    public struct StructInfo
    {
        public EnumInfo enumInfo; // Jenis info (makanan, suara, dll)

        [Space]
        public Sprite spriteIcon; // Ikon yang sesuai dengan jenis info
    }

    private void Awake()
    {
        audioTrigger = GetComponent<AudioTrigger>(); // Mengambil komponen AudioTrigger pada objek ini
    }

    // Mengatur panel dengan data hewan dan jenis info yang dipilih
    public void Setup(SOAnimal _soAnimal, EnumInfo _enumInfo)
    {
        soAnimal = _soAnimal; // Simpan data hewan
        enumInfo = _enumInfo; // Simpan jenis info

        // Tampilkan deskripsi atau mainkan suara sesuai jenis info
        switch (enumInfo)
        {
            case EnumInfo.Makanan:
                textDesc.text = soAnimal.strDescMakanan; // Tampilkan deskripsi makanan
                Open(); // Buka panel
                break;
            case EnumInfo.Informasi:
                textDesc.text = soAnimal.strDescInformasi; // Tampilkan deskripsi informasi
                Open(); // Buka panel
                break;
            case EnumInfo.Suara:
                audioTrigger.PlayAudio(soAnimal.sfxSuara); // Mainkan suara pendek
                break;
            case EnumInfo.SuaraPanjang:
                audioTrigger.PlayAudio(soAnimal.sfxSuaraPanjang); // Mainkan suara panjang
                break;
        }
    }

    // Membuka panel dan menampilkan ikon sesuai jenis info
    public override void Open()
    {
        base.Open(); // Jalankan fungsi buka panel dari induk

        imgIcon.sprite = arrStructInfo[(int)enumInfo].spriteIcon; // Tampilkan ikon sesuai jenis info
    }

    // Fungsi saat tombol BGM ditekan untuk mengaktifkan suara latar
    public void BtnUnMuteBGM()
    {
        audioManager.UnMuteBGM(); // Aktifkan suara latar

        // Ganti ikon tombol sesuai status BGM
        imgBtnBgm.sprite = audioManager.BoolBGMMute ? spriteMuteBGM : spriteUnmuteBGM;
    }
}

// Daftar jenis info yang bisa ditampilkan di panel
public enum EnumInfo
{
    Makanan, // Info tentang makanan
    Informasi, // Info umum
    Suara, // Suara pendek
    SuaraPanjang // Suara panjang
}
