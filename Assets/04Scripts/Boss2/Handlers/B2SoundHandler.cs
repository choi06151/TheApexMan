using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B2SoundHandler : MonoBehaviour
{
    [Header("한 번만 재생되는 소리")]
    [SerializeField] private AudioClip _phaze1AttackClip;
    [SerializeField] private AudioClip _phaze2AttackClip;
    [SerializeField] private AudioClip _deathClip;

    [Header("항상 재생되는 기본 소리")]
    [SerializeField] private AudioClip _walkClip;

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

    public void Phaze1AttackSound()
    {
        StartCoroutine(DelayedPhaze1AttackSound());
    }

    private IEnumerator DelayedPhaze1AttackSound()
    {
        yield return new WaitForSeconds(1.2f);

        _audioSource.PlayOneShot(_phaze1AttackClip);
    }

    public void Phaze2AttackSound()
    {
        StartCoroutine(DelayedPhaze2AttackSound());
    }

    private IEnumerator DelayedPhaze2AttackSound()
    {
        yield return new WaitForSeconds(0.5f);

        _audioSource.PlayOneShot(_phaze2AttackClip);
    }


    public void PlayDeathSound()
    {
        _audioSource.PlayOneShot(_deathClip);
    }
    public void MoveBGM()
    {
        _ambientAudioSource.clip = _walkClip;
        _ambientAudioSource.Play();
    }
    public void StopBGM()
    {
        _ambientAudioSource.Stop();
    }
}
