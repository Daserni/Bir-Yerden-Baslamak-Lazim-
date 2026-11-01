using System;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    [Serializable] public class Entry { public string name; public AudioClip clip; }

    [SerializeField] Entry[] sounds;          // ses efektleri ve müzikler aynı listede
    [SerializeField] AudioSource sfxSource, musicSource;
    readonly Dictionary<string, AudioClip> map = new();

    void Awake()
    {
        Instance = this;
        foreach (var s in sounds) map[s.name] = s.clip;
    }
    private void Start()
    {
        PlayMusic("bcm");
    }
    public void Play(string name, float pitchVariation = 0f)
    {
        if (!map.TryGetValue(name, out var clip)) { Debug.LogWarning($"Ses yok: {name}"); return; }
        sfxSource.pitch = 1f + UnityEngine.Random.Range(-pitchVariation, pitchVariation);
        sfxSource.PlayOneShot(clip);
    }

    public void PlayMusic(string name)
    {
        if (!map.TryGetValue(name, out var clip)) { Debug.LogWarning($"Müzik yok: {name}"); return; }
        musicSource.clip = clip; musicSource.loop = true; musicSource.Play();
    }
}