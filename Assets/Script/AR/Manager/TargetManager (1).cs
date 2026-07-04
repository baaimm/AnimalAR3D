using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetManager : MonoBehaviour
{
    // Instance statis dari TargetManager agar bisa diakses dari mana saja
    public static TargetManager Instance { get; private set; }

    // Menyimpan nilai rotasi berdasarkan gerakan swipe
    private float fltRotating;

    [Header("Reference")]
    // Referensi ke script Swipe untuk mendeteksi gerakan swipe
    [SerializeField] Swipe swipe;

    // Mengambil nilai rotasi saat ini
    public float FltRotating => fltRotating;

    // Fungsi yang dijalankan saat script pertama kali aktif
    private void Awake()
    {
        // Menetapkan instance TargetManager
        Instance = this;
    }

    // Fungsi yang dijalankan setiap frame
    private void Update()
    {
        // Mengatur nilai rotasi berdasarkan swipe yang sedang terjadi
        fltRotating = swipe.EnumSwipe == EnumSwipe.Begin ? swipe.FltDistanceX * (swipe.BoolSwipeLeft ? -1 : 1) : 0;
    }
}
