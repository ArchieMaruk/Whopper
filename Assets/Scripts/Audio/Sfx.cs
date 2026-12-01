using System.Collections.Generic;
using UnityEngine;

// Plays sound effects and music. No setup: put clips in Assets/Resources/Audio/
// named jump, slide, coin, hit, mission, music. Missing clips are skipped.
// Lives on its own DontDestroyOnLoad object, so the hit sound survives the
// scene change to Result. AudioListener.pause (LifecycleGuard) pauses it too.
public static class Sfx
{
    static AudioSource fx, music;
    static readonly Dictionary<string, AudioClip> cache = new();

    // Volumes 0..1, saved between sessions (set by VolumeSlider)
    const string MusicKey = "vol_music", FxKey = "vol_fx";
    public static float MusicVolume
    {
        get => PlayerPrefs.GetFloat(MusicKey, 0.2f);
        set { PlayerPrefs.SetFloat(MusicKey, value); if (music != null) music.volume = value; }
    }
    public static float FxVolume
    {
        get => PlayerPrefs.GetFloat(FxKey, 1f);
        set { PlayerPrefs.SetFloat(FxKey, value); if (fx != null) fx.volume = value; }
    }

    static void Init()
    {
        if (fx != null) return;
        var go = new GameObject("Sfx");
        Object.DontDestroyOnLoad(go);
        fx = go.AddComponent<AudioSource>();
        fx.playOnAwake = false;
        fx.volume = FxVolume;
        music = go.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.loop = true;
        music.volume = MusicVolume;
    }

    static AudioClip Get(string name)
    {
        if (!cache.TryGetValue(name, out var clip))
        {
            clip = Resources.Load<AudioClip>("Audio/" + name);
            cache[name] = clip;   // remembers null too, so a missing clip is only looked up once
        }
        return clip;
    }

    public static void Play(string name, float volume = 1f)
    {
        Init();
        var clip = Get(name);
        if (clip == null) return;
        fx.pitch = Random.Range(0.95f, 1.05f);   // slight variety so repeats don't sound robotic
        fx.PlayOneShot(clip, volume);
    }

    public static void PlayMusic(string name = "music")
    {
        Init();
        var clip = Get(name);
        if (clip == null || (music.isPlaying && music.clip == clip)) return;
        music.clip = clip;
        music.Play();
    }

    public static void StopMusic()
    {
        if (music != null) music.Stop();
    }
}
