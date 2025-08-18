using UnityEngine;

public class SoundController : Singleton<SoundController>
{
    const string BGM_VOLUME_KEY = "BGM_VOLUME";
    const string SFX_VOLUME_KEY = "SFX_VOLUME";
    const string BGM_ON_KEY = "BGM_ON";
    const string SFX_ON_KEY = "SFX_ON";

    const string SOUND_RESOURCE_ROOT = "Sounds";

    private ResourceManager _resourceManager;
    private Transform _playerRoot;
    private AudioSource _playerBgmSource;
    private AudioSource _playerSfxSource;

    public float BGMVolume { get; private set; }
    public float SFXVolume { get; private set; }
    public bool BGMOn { get; private set; }
    public bool SFXOn { get; private set; }

    public void Initialize(Transform playerRoot, ResourceManager resourceManager = null)
    {
        if (playerRoot == null)
        {
            Debug.LogError("[SoundController] Initialize 실패: playerRoot가 null 입니다.");
            return;
        }

        _resourceManager = resourceManager ?? _resourceManager ?? new ResourceManager();
        _playerRoot = playerRoot;

        _playerBgmSource = EnsureChildSource(_playerBgmSource, _playerRoot, "BGM", loop: true, spatialBlend: 0f);
        _playerSfxSource = EnsureChildSource(_playerSfxSource, _playerRoot, "SFX", loop: false, spatialBlend: 0f);

        LoadSettings();
        ApplySettingsToPlayerChannels();
    }

    AudioSource EnsureChildSource(AudioSource current, Transform parent, string name, bool loop, float spatialBlend)
    {
        if (current == null)
        {
            Transform t = parent.Find(name);
            if (t != null)
            {
                current = Util.GetOrAddComponent<AudioSource>(t.gameObject);
            }
            else
            {
                var go = new GameObject(name);
                go.transform.SetParent(parent, false);
                current = go.AddComponent<AudioSource>();
            }
        }

        current.transform.SetParent(parent, false);
        current.playOnAwake = false;
        current.loop = loop;
        current.spatialBlend = spatialBlend;
        return current;
    }

    void LoadSettings()
    {
        BGMVolume = PlayerPrefs.GetFloat(BGM_VOLUME_KEY, 1.0f);
        SFXVolume = PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 1.0f);
        BGMOn = PlayerPrefs.GetInt(BGM_ON_KEY, 1) == 1;
        SFXOn = PlayerPrefs.GetInt(SFX_ON_KEY, 1) == 1;
    }

    void ApplySettingsToPlayerChannels()
    {
        if (_playerBgmSource)
        {
            _playerBgmSource.volume = BGMVolume;
            _playerBgmSource.mute = !BGMOn;
        }
        if (_playerSfxSource)
        {
            _playerSfxSource.volume = SFXVolume;
            _playerSfxSource.mute = !SFXOn;
        }
    }

    public void SetBGMVolume(float volume)
    {
        BGMVolume = Mathf.Clamp01(volume);
        if (_playerBgmSource) _playerBgmSource.volume = BGMVolume;
        PlayerPrefs.SetFloat(BGM_VOLUME_KEY, BGMVolume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        SFXVolume = Mathf.Clamp01(volume);
        if (_playerSfxSource) _playerSfxSource.volume = SFXVolume;
        PlayerPrefs.SetFloat(SFX_VOLUME_KEY, SFXVolume);
        PlayerPrefs.Save();
    }

    public void SetBGMOn(bool isOn)
    {
        BGMOn = isOn;
        if (_playerBgmSource) _playerBgmSource.mute = !BGMOn;
        PlayerPrefs.SetInt(BGM_ON_KEY, BGMOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetSFXOn(bool isOn)
    {
        SFXOn = isOn;
        if (_playerSfxSource) _playerSfxSource.mute = !SFXOn;
        PlayerPrefs.SetInt(SFX_ON_KEY, SFXOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    // 플레이어 채널: BGM
    public void PlayBGM(AudioClip clip)
    {
        if (_playerBgmSource == null || clip == null) return;
        if (_playerBgmSource.clip == clip) return;
        _playerBgmSource.clip = clip;
        _playerBgmSource.volume = BGMVolume;
        _playerBgmSource.mute = !BGMOn;
        _playerBgmSource.Play();
    }

    public void PlayBGM(string name)
    {
        PlayBGM(GetBgmClip(name));
    }

    public void StopBGM() { if (_playerBgmSource) _playerBgmSource.Stop(); }
    public void PauseBGM() { if (_playerBgmSource) _playerBgmSource.Pause(); }
    public void UnpauseBGM() { if (_playerBgmSource) _playerBgmSource.UnPause(); }

    // 플레이어 채널: SFX
    public void PlaySFX(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (_playerSfxSource == null || clip == null || !SFXOn) return;
        _playerSfxSource.pitch = Mathf.Clamp(pitch, -3f, 3f);
        _playerSfxSource.PlayOneShot(clip, Mathf.Clamp01(volume) * SFXVolume);
    }

    public void PlaySFX(string name, float volume = 1f, float pitch = 1f)
    {
        PlaySFX(GetSfxClip(name), volume, pitch);
    }

    public void StopPlayerSFX() { if (_playerSfxSource) _playerSfxSource.Stop(); }

    // 외부 AudioSource에서 직접 재생
    public void PlayBGMOn(AudioSource target, AudioClip clip, bool loop = true, float volume = 1f, float pitch = 1f)
    {
        if (target == null || clip == null) return;
        target.Stop();
        target.loop = loop;
        target.pitch = Mathf.Clamp(pitch, -3f, 3f);
        target.volume = Mathf.Clamp01(volume) * BGMVolume;
        target.clip = clip;
        target.mute = !BGMOn;
        target.Play();
    }

    public void PlayBGMOn(AudioSource target, string name, bool loop = true, float volume = 1f, float pitch = 1f)
    {
        PlayBGMOn(target, GetBgmClip(name), loop, volume, pitch);
    }

    public void PlaySFXOn(AudioSource target, AudioClip clip, float volume = 1f, float pitch = 1f, bool useOneShot = true)
    {
        if (target == null || clip == null || !SFXOn) return;
        target.pitch = Mathf.Clamp(pitch, -3f, 3f);
        float v = Mathf.Clamp01(volume) * SFXVolume;
        if (useOneShot)
        {
            target.PlayOneShot(clip, v);
        }
        else
        {
            target.Stop();
            target.clip = clip;
            target.volume = v;
            target.Play();
        }
        target.mute = !SFXOn;
    }

    public void PlaySFXOn(AudioSource target, string name, float volume = 1f, float pitch = 1f, bool useOneShot = true)
    {
        PlaySFXOn(target, GetSfxClip(name), volume, pitch, useOneShot);
    }

    // 외부 AudioSource 제어
    public void StopOn(AudioSource target) { if (target) target.Stop(); }
    public void PauseOn(AudioSource target) { if (target) target.Pause(); }
    public void UnpauseOn(AudioSource target) { if (target) target.UnPause(); }

    // 로딩 유틸
    AudioClip GetBgmClip(string name) => LoadClip(NormalizeKey("BGM", name));
    AudioClip GetSfxClip(string name) => LoadClip(NormalizeKey("SFX", name));

    string NormalizeKey(string folder, string key)
    {
        if (string.IsNullOrEmpty(key)) return null;
        return key.StartsWith(folder + "/") ? key : $"{folder}/{key}";
    }

    AudioClip LoadClip(string normalizedKey)
    {
        if (string.IsNullOrEmpty(normalizedKey)) return null;
        return (_resourceManager ??= new ResourceManager())
            .LoadResource<AudioClip>($"{SOUND_RESOURCE_ROOT}/{normalizedKey}");
    }
}
