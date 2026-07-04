using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : Component
{
    // Menyimpan satu-satunya instance dari kelas ini
    private static T instance;

    // Mengakses instance tunggal dari kelas ini
    public static T Instance
    {
        get
        {
            // Jika belum ada instance, cari di scene
            if (instance == null)
            {
                instance = FindObjectOfType<T>();

                // Jika tetap tidak ditemukan, buat baru
                if (instance == null)
                {
                    GameObject obj = new GameObject();
                    obj.name = typeof(T).Name;

                    instance = obj.AddComponent<T>();
                }
            }

            return instance;
        }
    }

    // Fungsi yang dipanggil saat objek pertama kali dibuat
    protected virtual void Awake()
    {
        // Pastikan objek ini tidak punya parent
        transform.SetParent(null);

        // Jika belum ada instance, jadikan objek ini sebagai instance
        if (instance == null)
        {
            instance = this as T;
            // Jangan hancurkan objek ini saat pindah scene
            DontDestroyOnLoad(gameObject);
        }
        // Jika sudah ada instance lain, hancurkan objek ini
        else if (instance != this)
            Destroy();
    }

    // Fungsi untuk menghancurkan objek ini
    protected virtual void Destroy()
    {
        Destroy(gameObject);
    }
}
