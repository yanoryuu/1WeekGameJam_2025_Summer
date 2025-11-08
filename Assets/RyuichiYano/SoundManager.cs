using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using R3; // ← 追加（ReactiveProperty / Observable拡張）

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    public AudioSource bgmSource;
    public AudioSource seSource;
    public List<AudioClip> seClips;
    public List<AudioClip> bgmClips;
    private Dictionary<string, AudioClip> seDict = new Dictionary<string, AudioClip>();
    private Dictionary<string, AudioClip> bgmDict = new Dictionary<string, AudioClip>();
    private ReactiveProperty<float> bgmVolume = new ReactiveProperty<float>(1.5f);
    private ReactiveProperty<float> seVolume = new ReactiveProperty<float>(1.0f);
    public Slider bgmSlider;
    public Slider seSlider;

    void Awake()
    {
        // シングルトン化
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            foreach (var clip in seClips) seDict[clip.name] = clip;
            foreach (var clip in bgmClips) bgmDict[clip.name] = clip;

            Bind(); // ここでReactiveバインド
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySE(string name)
    {
        if (seDict.ContainsKey(name)) seSource.PlayOneShot(seDict[name]);
    }
    public void PlayBGM(string name)
    {
        if (bgmDict.ContainsKey(name))
        {
            bgmSource.clip = bgmDict[name];
            bgmSource.loop = true;
            bgmSource.Play();
            Debug.Log("BGM Play: " + name);
        }
        Debug.LogWarning("BGM not found: " + name);
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    private void Bind()
    {
        // Slider → ReactiveProperty
        bgmSlider.OnValueChangedAsObservable()
            .Subscribe(value => bgmVolume.Value = value)
            .AddTo(this);

        seSlider.OnValueChangedAsObservable()
            .Subscribe(value => seVolume.Value = value)
            .AddTo(this);

        // ReactiveProperty → AudioSource
        bgmVolume.Subscribe(value => bgmSource.volume = value).AddTo(this);
        seVolume.Subscribe(value => seSource.volume = value).AddTo(this);

        // 初期値をSliderに反映
        bgmSlider.value = bgmVolume.Value;
        seSlider.value = seVolume.Value;
    }
}