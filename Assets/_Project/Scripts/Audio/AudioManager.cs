using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private Dictionary<SfxType, AudioClip> sounds;
    [SerializeField] private AudioSource sfxSource;

    public static AudioManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            DestroyImmediate(this);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(this);
    }

    private void OnEnable()
    {
        SfxSlider.OnSfxVolumeChanged += SetVolume;
    }

    private void OnDisable()
    {
        SfxSlider.OnSfxVolumeChanged -= SetVolume;
    }

    public void PlaySfx(SfxType type)
    {
        sfxSource.PlayOneShot(sounds[type]);
    }

    public void SetVolume(float value)
    {
        sfxSource.volume = value;
    }
}
