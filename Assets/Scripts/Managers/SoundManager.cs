using System;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class SoundManager : Singleton<SoundManager>
{
    [SerializeField] 
    private SerializedDictionary<Constants.SoundName, AudioClip> SoundDict = new();

    private AudioSource _bgmSource;
    private AudioSource _sfxSource;

    protected override void Initialize()
    {
        // BGM용 AudioSource
        _bgmSource = gameObject.AddComponent<AudioSource>();
        _bgmSource.loop = true;
        _bgmSource.playOnAwake = false;

        // SFX용 AudioSource
        _sfxSource = gameObject.AddComponent<AudioSource>();
        _sfxSource.loop = false;
        _sfxSource.playOnAwake = false;
    }

    private void Start()
    {
        SetBgmMute(GameManager.Instance.Data.BgmMute);
        SetSfxMute(GameManager.Instance.Data.SfxMute);
    }

    public void PlayBgm(AudioClip clip, float volume = 1f)
    {
        if (_bgmSource.clip == clip || clip == null) return;
        _bgmSource.clip = clip;
        _bgmSource.volume = volume;
        _bgmSource.Play();
    }

    public void PlayBgm(Constants.SoundName clipName, float volume = 1f)
    {
        if (!SoundDict.TryGetValue(clipName, out var clip))
        {
            return;
        }

        PlayBgm(clip, volume);
    }

    public void StopBgm()
    {
        _bgmSource.Stop();
    }
    
    public void ResumeBgm()
    {
        if (_bgmSource.clip != null && !_bgmSource.isPlaying)
        {
            _bgmSource.Play();
        }
    }

    public void SetBgmMute(bool bgmMute)
    {
        _bgmSource.mute = bgmMute;
    }

    public void PlaySfx(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        _sfxSource.PlayOneShot(clip, volume);
    }

    public void PlaySfx(Constants.SoundName clipName, float volume = 1f)
    {
        if (!SoundDict.TryGetValue(clipName, out var clip))
        {
            return;
        }

        PlaySfx(clip, volume);
    }
    
    public void SetSfxMute(bool sfxMute)
    {
        _sfxSource.mute = sfxMute;
    }
}