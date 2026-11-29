using System;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private Dictionary<SfxType, AudioClip> sounds;
    [SerializeField] private AudioSource audioSource;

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

    public void PlaySfx(SfxType type)
    {
        audioSource.PlayOneShot(sounds[type]);
    }
}
