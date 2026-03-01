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
    public AudioClip turnOnLamp;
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
        //GameEvents.OnTurnOnLamp += () => PlaySoundEffect(turnOnLamp);
        //GameEvents.OnKeyboard += () => PlaySoundEffect(keyboard);
        //GameEvents.OnNewspaper += () => PlaySoundEffect(newspaper);
        GameEvents.OnFolderOpened += () => PlaySoundEffect(openFolder);
        GameEvents.OnFolderClosed += () => PlaySoundEffect(closeFolder);
        GameEvents.OnStampPicked += () => PlaySoundEffect(pickStamp);
        GameEvents.OnStampPlaced += (status) => PlaySoundEffect(placeStamp);
        GameEvents.OnDocumentInspected += () => PlaySoundEffect(pickDocument);
        GameEvents.OnDocumentTurnPage += () => PlaySoundEffect(turnPage);
        GameEvents.OnPhotoInspected = () => PlaySoundEffect(pickFiles);
        
    }

    private void OnDisable()
    {
        //GameEvents.OnTurnOnLamp -= () => PlaySoundEffect(turnOnLamp);
        //GameEvents.OnKeyboard -= () => PlaySoundEffect(keyboard);
        //GameEvents.OnNewspaper -= () => PlaySoundEffect(newspaper);
        GameEvents.OnFolderOpened -= () => PlaySoundEffect(openFolder);
        GameEvents.OnFolderClosed -= () => PlaySoundEffect(closeFolder);
        GameEvents.OnStampPicked -= () => PlaySoundEffect(pickStamp);
        GameEvents.OnStampPlaced -= (status) => PlaySoundEffect(placeStamp);
        GameEvents.OnDocumentInspected -= () => PlaySoundEffect(pickDocument);
        GameEvents.OnDocumentTurnPage -= () => PlaySoundEffect(turnPage);
        GameEvents.OnPhotoInspected -= () => PlaySoundEffect(pickFiles);
    }

    private void Start()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            mainSource.clip = backgroundMusic;
            mainSource.Play();
        }
    }

    private void PlaySoundEffect(AudioClip soundEffect)
    {
        effectSource.clip = soundEffect;
        effectSource.Play();
    }
}