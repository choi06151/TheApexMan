using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1SoundHandler : MonoBehaviour
{
    [Header("한 번만 재생되는 소리")]
    [SerializeField] private AudioClip _shootClip;

    [SerializeField] private AudioClip _attack0Clip;
    [SerializeField] private AudioClip _attack1Clip;
    [SerializeField] private AudioClip _attack2Clip;
    [SerializeField] private AudioClip _deathClip;

    [SerializeField] private AudioClip _jumpSmashClip;
    [SerializeField] private AudioClip _jumpSwing0Clip;
    [SerializeField] private AudioClip _jumpSwing1Clip;

    [Header("항상 재생되는 기본 소리")]
    [SerializeField] private AudioClip _p1WalkClip;
    [SerializeField] private AudioClip _p2WalkClip;

    [Header("Trigger AudioSource 컴포넌트")]
    [SerializeField] private AudioSource _audioSource;

    [Header("BGM AudioSource 컴포넌트")]
    [SerializeField] private AudioSource _ambientAudioSource;

    private void Awake()
    {
        Phaze1MoveBGM();
        _ambientAudioSource.loop = true;
        _ambientAudioSource.playOnAwake = true;
        _ambientAudioSource.spatialBlend = 1f;
        _ambientAudioSource.volume = 0.5f;
    }

    public void PlayShootSound()
    {
        StartCoroutine(DelayedPlayShootSound());
    }
    private IEnumerator DelayedPlayShootSound()
    {
        yield return new WaitForSeconds(0.1f);

        _audioSource.PlayOneShot(_shootClip);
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
        else if (idx == 2)
            _audioSource.PlayOneShot(_attack2Clip);
    }
    public void PlayerJumpSmashSound()
    {
        StartCoroutine(DelayedJumpSmashSound());
    }
    private IEnumerator DelayedJumpSmashSound()
    {
        yield return new WaitForSeconds(0.08f);

        _audioSource.PlayOneShot(_jumpSmashClip);
    }

    public void PlayerJumpSwingSound(int idx)
    {
        StartCoroutine(DelayedJumpSwingSound(idx));
    }
    private IEnumerator DelayedJumpSwingSound(int idx)
    {
        yield return new WaitForSeconds(0.85f);

        if (idx == 0)
            _audioSource.PlayOneShot(_jumpSwing0Clip);
        else if (idx == 1)
            _audioSource.PlayOneShot(_jumpSwing1Clip);
    }

    public void PlayerComboSound()
    {
        StartCoroutine(DelayedComboSound());
    }
    private IEnumerator DelayedComboSound()
    {
        yield return new WaitForSeconds(0.2f);
        _audioSource.PlayOneShot(_jumpSwing1Clip);
    }

    public void PlayerAlbowComboSound()
    {
        StartCoroutine(DelayedAlbowComboSound());
    }
    private IEnumerator DelayedAlbowComboSound()
    {
        yield return new WaitForSeconds(0.2f);
        _audioSource.PlayOneShot(_jumpSwing0Clip);
    }

    public void PlayDeathSound()
    {
        _audioSource.PlayOneShot(_deathClip);
    }
    public void Phaze1MoveBGM()
    {
        _ambientAudioSource.clip = _p1WalkClip;
        _ambientAudioSource.Play();
    }
    public void Phaze2MoveBGM()
    {
        _ambientAudioSource.clip = _p2WalkClip;
        _ambientAudioSource.Play();
    }
    public void StopBGM()
    {
        _ambientAudioSource.Stop();
    }
}
