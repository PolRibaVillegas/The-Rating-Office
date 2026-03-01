using System;
using UnityEngine;

public static class GameEvents
{
    public static Action OnFolderOpened;
    public static Action OnFolderClosed;

    public static Action OnObjectDropped;
    
    public static Action OnStampPicked;
    public static Action<bool> OnStampPlaced;
    
    public static Action OnPhotoInspected;
    public static Action OnDocumentInspected;
    public static Action OnNewspaperInspected;
    public static Action OnDocumentTurnPage;
    
    public static Action OnInspectionFinished;

    public static Action OnFolderDropped;

    public static Action OnTimeFinish;
    
    public static Action SwitchLamp;

    public static void TriggerFolderOpened() => OnFolderOpened?.Invoke();
    public static void TriggerFolderClosed() => OnFolderClosed?.Invoke();
    public static void TriggerObjectDropped() => OnObjectDropped?.Invoke();
    public static void TriggerOnStampPlaced(bool status) => OnStampPlaced?.Invoke(status);

    public static void TriggerFolderDropped() => OnFolderDropped?.Invoke();

    public static void TriggerTimeFinish() => OnTimeFinish?.Invoke(); // for TimeManager
}
