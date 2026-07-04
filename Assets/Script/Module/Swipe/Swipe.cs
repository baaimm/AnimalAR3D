using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Swipe : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    // Menyimpan posisi awal sentuhan saat pengguna mulai menggeser
    private Vector2 v2FirstTouchPos;

    // Event yang akan dipanggil saat terjadi swipe (geser)
    private Action<EnumSwipe> onSwipe;

    // Menyimpan status swipe saat ini (mulai atau selesai)
    private EnumSwipe enumSwipe;

    // Jarak horizontal antara posisi awal dan posisi saat ini
    private float fltDistanceX;
    // Jarak vertikal antara posisi awal dan posisi saat ini
    private float fltDistanceY;
    // Nilai untuk menentukan arah swipe (kiri/kanan)
    private float fltDot;

    // Menyimpan apakah swipe ke kiri
    private bool boolSwipeLeft;

    // Mengambil status swipe saat ini
    public EnumSwipe EnumSwipe => enumSwipe;

    // Mengambil jarak horizontal swipe
    public float FltDistanceX => fltDistanceX;
    // Mengambil jarak vertikal swipe
    public float FltDistanceY => fltDistanceY;

    // Mengambil apakah swipe ke kiri
    public bool BoolSwipeLeft => boolSwipeLeft;

    // Menambahkan fungsi yang akan dipanggil saat swipe terjadi
    public void AddListener(Action<EnumSwipe> _onSwipe)
    {
        onSwipe += _onSwipe;
    }

    // Menghapus fungsi yang akan dipanggil saat swipe terjadi
    public void RemoveListener(Action<EnumSwipe> _onSwipe)
    {
        onSwipe -= _onSwipe;
    }

    // Dipanggil saat pengguna mulai menggeser layar
    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("BEGIN");

        v2FirstTouchPos = eventData.position;

        enumSwipe = EnumSwipe.Begin;
        onSwipe?.Invoke(enumSwipe);
    }

    // Dipanggil saat pengguna sedang menggeser layar
    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("ON");

        Vector2 v2InputPos = eventData.position;

        fltDistanceX = Mathf.Abs(v2FirstTouchPos.x - v2InputPos.x);
        fltDistanceY = Mathf.Abs(v2FirstTouchPos.y - v2InputPos.y);
        fltDot = Vector2.Dot(v2FirstTouchPos, Vector3.Normalize(v2FirstTouchPos - v2InputPos));
        boolSwipeLeft = fltDot > 0;
    }

    // Dipanggil saat pengguna selesai menggeser layar
    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("END");

        enumSwipe = EnumSwipe.End;
        onSwipe?.Invoke(enumSwipe);
    }
}

// Interface untuk objek yang ingin menerima event swipe
public interface ISwipe
{
    void OnSwipe(EnumSwipe _enumSwipe);
}

// Enum untuk status swipe (mulai atau selesai)
public enum EnumSwipe
{
    Begin,
    End,
}
