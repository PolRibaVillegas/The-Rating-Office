using System;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Source")]
    public AudioSource mainSource;
    public AudioSource effectSource;

    [Header("Audio Clips")]
    public AudioClip backgroundMusic;

    public AudioClip backgroundNoise;
    public AudioClip switchLamp;
    public AudioClip keyboard;
    public AudioClip newspaper;
    public AudioClip openFolder;
    public AudioClip closeFolder;
    public AudioClip pickDocument;
    public AudioClip turnPage;
    public AudioClip pickFiles;
    public AudioClip pickStamp;
    public AudioClip placeStamp;
    public AudioClip pictures;

    private void OnEnable()
    {
        GameEvents.OnDayStarted += OnDayStarted;
        GameEvents.SwitchLamp += OnSwitchLamp;
        GameEvents.OnKeyboard += OnKeyboard;
        GameEvents.OnFolderOpened += OnFolderOpened;
        GameEvents.OnFolderClosed += OnFolderClosed;
        GameEvents.OnStampPicked += OnStampPicked;
        GameEvents.OnStampPlaced += OnStampPlaced;
        GameEvents.OnPhotoInspected += OnPhotoInspected;
        GameEvents.OnNewspaperInspected += OnNewspaperInspected;
        GameEvents.OnDocumentInspected += OnDocumentInspected;
        GameEvents.OnDocumentTurnPage += OnDocumentTurnPage;
    }

    private void OnDisable()
    {
        GameEvents.OnDayStarted -= OnDayStarted;
        GameEvents.SwitchLamp -= OnSwitchLamp;
        GameEvents.OnKeyboard -= OnKeyboard;
        GameEvents.OnFolderOpened -= OnFolderOpened;
        GameEvents.OnFolderClosed -= OnFolderClosed;
        GameEvents.OnStampPicked -= OnStampPicked;
        GameEvents.OnStampPlaced -= OnStampPlaced;
        GameEvents.OnPhotoInspected -= OnPhotoInspected;
        GameEvents.OnNewspaperInspected -= OnNewspaperInspected;
        GameEvents.OnDocumentInspected -= OnDocumentInspected;
        GameEvents.OnDocumentTurnPage -= OnDocumentTurnPage;
    }

    private void Start()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void PlayBackgroundMusic()
    {
        Debug.Log("Playing background music");
        if (mainSource == null || backgroundMusic == null)
        {
            return;
        }
        
        mainSource.clip = backgroundMusic;
        mainSource.loop = true;
        mainSource.Play();
        Debug.Log("Background music started");
    }
    
    public void StopBackgroundMusic()
    {
        if (mainSource == null)
        {
            return;
        }
        
        mainSource.Stop();
    }

    private void PlaySoundEffect(AudioClip soundEffect)
    {
        if (effectSource == null || soundEffect == null)
        {
            return;
        }
        
        effectSource.clip = soundEffect;
        effectSource.Play();
    }
    
    private void OnDayStarted(List<GameDataSO> games) => PlayBackgroundMusic();
    private void OnSwitchLamp(bool isOn) => PlaySoundEffect(switchLamp);
    private void OnKeyboard() => PlaySoundEffect(keyboard);
    private void OnFolderOpened() => PlaySoundEffect(openFolder);
    private void OnFolderClosed() => PlaySoundEffect(closeFolder);
    private void OnStampPicked() => PlaySoundEffect(pickStamp);
    private void OnStampPlaced() => PlaySoundEffect(placeStamp);
    private void OnPhotoInspected() => PlaySoundEffect(pickFiles);
    private void OnNewspaperInspected() => PlaySoundEffect(newspaper);
    private void OnDocumentInspected() => PlaySoundEffect(pickDocument);
    private void OnDocumentTurnPage() => PlaySoundEffect(turnPage);
}