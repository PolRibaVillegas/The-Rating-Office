using System;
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
        GameEvents.SwitchLamp += (isOn) => PlaySoundEffect(switchLamp);
        //GameEvents.OnKeyboard += () => PlaySoundEffect(keyboard);
        GameEvents.OnFolderOpened += () => PlaySoundEffect(openFolder);
        GameEvents.OnFolderClosed += () => PlaySoundEffect(closeFolder);
        GameEvents.OnStampPicked += () => PlaySoundEffect(pickStamp);
        GameEvents.OnStampPlaced += (status) => PlaySoundEffect(placeStamp);
        GameEvents.OnPhotoInspected += () => PlaySoundEffect(pickFiles);
        GameEvents.OnNewspaperInspected += () => PlaySoundEffect(newspaper);
        GameEvents.OnDocumentInspected += () => PlaySoundEffect(pickDocument);
        GameEvents.OnDocumentTurnPage += () => PlaySoundEffect(turnPage);
    }

    private void OnDisable()
    {
        GameEvents.SwitchLamp -= (isOn) => PlaySoundEffect(switchLamp);
        //GameEvents.OnKeyboard -= () => PlaySoundEffect(keyboard);
        GameEvents.OnFolderOpened -= () => PlaySoundEffect(openFolder);
        GameEvents.OnFolderClosed -= () => PlaySoundEffect(closeFolder);
        GameEvents.OnStampPicked -= () => PlaySoundEffect(pickStamp);
        GameEvents.OnStampPlaced -= (status) => PlaySoundEffect(placeStamp);
        GameEvents.OnPhotoInspected -= () => PlaySoundEffect(pickFiles);
        GameEvents.OnNewspaperInspected -= () => PlaySoundEffect(newspaper);
        GameEvents.OnDocumentInspected -= () => PlaySoundEffect(pickDocument);
        GameEvents.OnDocumentTurnPage -= () => PlaySoundEffect(turnPage);
    }

    private void Start()
    {
        if (Instance == null)
        {
            Instance = this;
            PlayBackgroundMusic();
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            enabled = false;
            Destroy(gameObject);
        }
    }
    
    public void PlayBackgroundMusic()
    {
        if (mainSource == null || backgroundMusic == null)
        {
            return;
        }
        
        mainSource.clip = backgroundMusic;
        mainSource.Play();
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
}