using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E3SoundHandler : MonoBehaviour
{
    [Header("한 번만 재생되는 소리")]
    [SerializeField] private AudioClip _attackClip;
    [SerializeField] private AudioClip _deathClip;

    [Header("항상 재생되는 기본 소리")]
    [SerializeField] private AudioClip _flyClip;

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

    public void PlayAttackSound()
    {
        _audioSource.PlayOneShot(_attackClip);
    }

    public void PlayDeathSound()
    {
        _audioSource.PlayOneShot(_deathClip);
    }
    public void MoveBGM()
    {
        _ambientAudioSource.clip = _flyClip;
        _ambientAudioSource.Play();
    }
}
