using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Source Settings")]
    private AudioSource _audioSource; // 복제용 AudioSource (소리 출력용 프리팹)
    
    private void Awake()
    {
        // 싱글턴 패턴
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (_audioSource == null)
        {
            _audioSource = GetComponent<AudioSource>();
        }

        // 동적으로 AudioSource 생성
        
        _audioSource.PlayOneShot(clip, volume);

        // clip 길이 후 자동 파괴
    }
}