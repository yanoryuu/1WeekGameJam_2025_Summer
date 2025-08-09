using UnityEngine;
using System.Collections.Generic;

public class SoundManager : MonoBehaviour {
    public static SoundManager Instance;
    public AudioSource bgmSource;
    public AudioSource seSource;
    public List<AudioClip> seClips;
    public List<AudioClip> bgmClips;
    private Dictionary<string, AudioClip> seDict = new Dictionary<string, AudioClip>();
    private Dictionary<string, AudioClip> bgmDict = new Dictionary<string, AudioClip>();
    private float bgmVolume = 0.5f;
    private float seVolume = 1.0f;

    void Awake() {
        // シングルトン化
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            foreach (var clip in seClips) seDict[clip.name] = clip;
            foreach (var clip in bgmClips) bgmDict[clip.name] = clip;
        } else {
            Destroy(gameObject);
        }
    }

    public void PlaySE(string name) {
        if (seDict.ContainsKey(name)) seSource.PlayOneShot(seDict[name]);
    }
    public void PlayBGM(string name) {
        if (bgmDict.ContainsKey(name)) {
            bgmSource.clip = bgmDict[name];
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }
    
    public void SetBGMVolume(float volume) {
        bgmVolume = volume;
        bgmSource.volume = bgmVolume;
    }
    public void SetSEVolume(float volume) {
        seVolume = volume;
        seSource.volume = seVolume;
    }
    
    public void StopBGM() {
        bgmSource.Stop();
    }
}