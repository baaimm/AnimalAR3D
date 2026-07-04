using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : Singleton<AudioManager>
{
    [SerializeField] AudioSource audioBGM; // Pemutar audio untuk musik latar (background music)
    [SerializeField] AudioSource audioSFX; // Pemutar audio untuk efek suara (sound effect)

    [Space]
    [SerializeField] float fltSeamlessSpeed = .3f; // Kecepatan transisi volume saat mengganti musik latar

    public bool BoolBGMMute => audioBGM.mute; // Mengecek apakah musik latar sedang dibisukan
    public bool BoolSFXMute => audioSFX.mute; // Mengecek apakah efek suara sedang dibisukan

    public float FltVolumeBGM => audioBGM.volume; // Mendapatkan nilai volume musik latar
    public float FltVolumeSFX => audioSFX.volume; // Mendapatkan nilai volume efek suara

    // Fungsi yang dipanggil saat objek dihancurkan, untuk mengatur ulang musik latar
    protected override void Destroy()
    {
        if (Instance)
            Instance.SetBGM(audioBGM.clip, true);

        base.Destroy();
    }

    // Membalik status bisu pada musik latar (mute/unmute)
    public void UnMuteBGM()
    {
        audioBGM.mute = !audioBGM.mute;
    }

    // Membalik status bisu pada efek suara (mute/unmute)
    public void UnMuteSFX()
    {
        audioSFX.mute = !audioSFX.mute;
    }

    // Mengatur volume musik latar
    public void SetVolumeBGM(float _fltVolume)
    {
        audioBGM.volume = _fltVolume;
    }

    // Mengatur volume efek suara
    public void SetVolumeSFX(float _fltVolume)
    {
        audioSFX.volume = _fltVolume;
    }

    // Mengganti musik latar, bisa dengan transisi halus (seamless) atau langsung
    public void SetBGM(AudioClip _audioClip, bool _boolSeamless = false)
    {
        if (audioBGM.clip == _audioClip) return;

        if (_boolSeamless)
        {
            StopAllCoroutines();
            StartCoroutine(CoroutineSeamless(audioBGM, _audioClip));
        }
        else
        {
            audioBGM.Stop();
            audioBGM.clip = _audioClip;
            audioBGM.Play();
        }
    }

    // Coroutine untuk transisi volume secara halus saat mengganti musik latar
    private IEnumerator CoroutineSeamless(AudioSource _audioSource, AudioClip _audioClip)
    {
        float fltVolume = _audioSource.volume;

        while (_audioSource.volume > 0)
        {
            _audioSource.volume -= Time.deltaTime * fltSeamlessSpeed;

            yield return null;
        }

        audioBGM.Stop();
        audioBGM.clip = _audioClip;
        audioBGM.Play();

        while (_audioSource.volume < fltVolume)
        {
            _audioSource.volume += Time.deltaTime * fltSeamlessSpeed;

            yield return null;
        }
    }

    // Memainkan efek suara tertentu
    public void SetSFX(AudioClip _audioClip)
    {
        audioSFX.Stop();
        audioSFX.clip = _audioClip;
        audioSFX.Play();
    }
}
