using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E6SoundHandler : MonoBehaviour
{
    [Header("한 번만 재생되는 소리")]
    [SerializeField] private AudioClip _attack0Clip;
    [SerializeField] private AudioClip _attack1Clip;
    [SerializeField] private AudioClip _attack2Clip;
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

    public void PlayAttackSound(int idx)
    {
        StartCoroutine(DelayedPlayAttackSound(idx));
    }

    private IEnumerator DelayedPlayAttackSound(int idx)
    {
        yield return new WaitForSeconds(0.3f);

        if (idx == 0)
            _audioSource.PlayOneShot(_attack0Clip);
        else if (idx == 1)
            _audioSource.PlayOneShot(_attack1Clip);
        else if(idx == 2)
            _audioSource.PlayOneShot(_attack2Clip);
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

