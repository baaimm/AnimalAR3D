using UnityEngine;

[CreateAssetMenu(fileName = "Animal - ", menuName = "ScriptableObject/Animal")]
public class SOAnimal : ScriptableObject
{
    // Penjelasan makanan yang dimakan oleh hewan ini
    [TextArea(2, 5)]
    public string strDescMakanan;

    // Penjelasan informasi umum tentang hewan ini
    [TextArea(2, 5)]
    public string strDescInformasi;

    [Space]
    // Suara pendek yang dikeluarkan oleh hewan ini
    public AudioClip sfxSuara;

    // Suara panjang yang dikeluarkan oleh hewan ini
    public AudioClip sfxSuaraPanjang;
}
