using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Source Settings")]
    [SerializeField]
    private AudioSource _audioSource; // 복제용 AudioSource (소리 출력용 프리팹)
    [SerializeField]
    private AudioSource _backgroundAudioSource; // 복제용 AudioSource (소리 출력용 프리팹)
    
    [Header("Audio Settings Image")]
    public Image offImage;
    public Image onImage;
    
    private void Awake()
    {
        // 싱글턴 패턴
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
      
        VolumeOnOff(true);
    }

    public void PlaySound(AudioClip clip,float volume = 1.0f)
    {
        if (_audioSource == null)
        {
            _audioSource = GetComponent<AudioSource>();
        }

        // 동적으로 AudioSource 생성
        
        _audioSource.PlayOneShot(clip, _audioSource.volume*volume);

        // clip 길이 후 자동 파괴
    }
    
    public void StopSound()
    {
        if (_audioSource.isPlaying)
        {
            // 현재 재생중인 사운드를 페이드아웃
            _audioSource.DOFade(0f, 0.5f)
                .OnComplete(() =>
                {
                    _audioSource.Stop();      // 재생 종료
                    _audioSource.volume = 1f; // 볼륨 초기화
                });
        }
    }
    

    public void VolumeOnOff(bool isOn)
    {
        _audioSource.volume = isOn ? 1f : 0f;
        _backgroundAudioSource.volume = isOn ? 1f : 0f;
        if (isOn)
        {
            onImage.enabled = true;
            offImage.enabled = false;
        }
        else
        {
            onImage.enabled = false;
            offImage.enabled = true;
        }
    }
    
    public void PlayBackGroundSound(AudioClip clip)
    {
        

        if (_backgroundAudioSource.isPlaying)
        {
            _backgroundAudioSource.DOFade(0f, 0.5f)
                .OnComplete(() =>
                {
                    _backgroundAudioSource.Stop();
                    _backgroundAudioSource.clip = clip;
                    _backgroundAudioSource.volume = 0f;
                    _backgroundAudioSource.loop = true;
                    _backgroundAudioSource.Play();
                    _backgroundAudioSource.DOFade(1f, 0.5f);
                });
        }
        else
        {
            _backgroundAudioSource.clip = clip;
            _backgroundAudioSource.loop = true;
            _backgroundAudioSource.Play();
        }
        
    }
   
    
}