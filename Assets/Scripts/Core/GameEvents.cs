using System;
using System.Collections.Generic;
using UnityEngine;

public static class GameEvents
{
    public static Action OnFolderDropped;
    public static Action OnFolderOpened;
    public static Action OnFolderClosed;

    public static Action OnObjectDropped;
    
    public static Action OnStampPicked;
    public static Action OnStampPlaced;
    
    public static Action OnPhotoInspected;

    public static Action OnDocumentInspected;
    public static Action OnDocumentTurnPage;
    
    public static Action OnNewspaperInspected;
    
    public static Action OnInspectionFinished;
    
    public static Action<bool> SwitchLamp;
    public static Action OnKeyboard;
    
    public static Action<bool> OnTimeFinished;
    public static Action OnNextScene;

    public static Action<List<GameDataSO>> OnDayStarted;
}
