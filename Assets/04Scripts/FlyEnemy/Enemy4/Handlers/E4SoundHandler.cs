using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E4SoundHandler : MonoBehaviour
{
    [Header("항상 재생되는 기본 소리")]
    [SerializeField] private AudioClip _walkClip;
    [SerializeField] private AudioClip _runClip;

    [Header("Trigger AudioSource 컴포넌트")]
    [SerializeField] private AudioSource _audioSource;

    [Header("BGM AudioSource 컴포넌트")]
    [SerializeField] private AudioSource _ambientAudioSource;

    private void Awake()
    {
        MoveBGM();
        _ambientAudioSource.loop = true;
        _ambientAudioSource.playOnAwake = true;
        _ambientAudioSource.spatialBlend = 1f;
        _ambientAudioSource.volume = 0.5f;
    }

    public void MoveBGM()
    {
        _ambientAudioSource.clip = _walkClip;
        _ambientAudioSource.Play();
    }
    public void RunBGM()
    {
        _ambientAudioSource.clip = _runClip;
        _ambientAudioSource.Play();
    }
    public void StopBGM()
    {
        _ambientAudioSource.Stop();
    }
}

