using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Source")]
    public AudioSource _mainSource;
    public AudioSource _effectSource;

    [Header("Audio Clips")]
    public AudioClip _backgroundMusic;

    public AudioClip _openFolder;

    private void OnEnable()
    {
        GameEvents.OnFolderOpened += OpenFolderSound;
    }

    private void OnDisable()
    {
        GameEvents.OnFolderOpened -= OpenFolderSound;
    }

    private void Start()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            _mainSource.clip = _backgroundMusic;
            _mainSource.Play();
        }
    }

    private void PlaySoundEffect(AudioClip soundEffect)
    {
        _effectSource.clip = soundEffect;
        _effectSource.Play();
    }

    private void OpenFolderSound()
    {
        PlaySoundEffect(_openFolder);
    }
}