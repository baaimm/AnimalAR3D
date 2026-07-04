using System;
using UnityEngine;

public class ImageTargetAnimal : MonoBehaviour
{
    [SerializeField] SOAnimal soAnimal; // Data hewan yang akan ditampilkan

    [Space]
    [SerializeField] Transform transModel; // Transformasi model 3D hewan di scene

    [SerializeField] float fltRotateSpeed = 100f; // Kecepatan rotasi model hewan
    private float fltRotating; // Nilai rotasi yang sedang diterapkan

    [Header("Reference")]
    [SerializeField] PanelInfoMenu panelInfoMenu; // Panel UI untuk menampilkan info hewan
    [SerializeField] TargetManager targetManager; // Pengelola target AR yang terdeteksi

    private void Update()
    {
        // Jika objek tidak aktif, hentikan proses
        if (!gameObject.activeSelf) return;

        // Ambil nilai rotasi dari TargetManager
        fltRotating = targetManager.FltRotating;
    }

    private void FixedUpdate()
    {
        // Memutar model hewan sesuai nilai rotasi
        Rotating(fltRotating);
    }

    private void Rotating(float _fltRotation)
    {
        // Memutar model hewan di sumbu Y berdasarkan input rotasi
        transModel.Rotate(0, (_fltRotation * fltRotateSpeed * Time.deltaTime) * -1, 0);
    }

    public void OnTargetFound()
    {
        // Menampilkan info hewan saat target AR ditemukan
        panelInfoMenu.Setup(soAnimal);
    }

    public void OnTargetLost()
    {
        // Mereset info hewan saat target AR hilang
        if (gameObject.scene.isLoaded)
            panelInfoMenu.ResetData(soAnimal);
    }
}
