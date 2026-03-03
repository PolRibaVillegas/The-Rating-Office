using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class FolderManager : MonoBehaviour
{
    public static FolderManager Instance { get; private set; }
    
    public Folder CurrentFolder { get; private set; }

    [Header("Prefabs")]
    [SerializeField] private GameObject _folderPrefab;
    [SerializeField] private GameObject _documentPrefab;
    [SerializeField] private GameObject _photoPrefab;

    [Header("UI Limits")]
    [SerializeField] private Vector2 _maxDocumentSize = new (180f, 500f);
    [SerializeField] private Vector2 _maxPhotoSize = new (300f, 300f);
    
    [Header("Folder Configuration")]
    [SerializeField] private Transform _interactableWorld;
    [SerializeField] private RectTransform _remainFoldersPosition;
    [SerializeField] private DetectFolder _detectFolder;

    private List<Folder> _foldersNotRatted = new List<Folder>();
    private List<Folder> _foldersRatted = new List<Folder>();
    private Folder _currentFolder = null;
    private List<bool> _gamesWellRated = new List<bool>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        GameEvents.OnFolderDropped += SaveFolder;
        GameEvents.OnDayStarted += CreateFolders;
    }

    private void OnDisable()
    {
        GameEvents.OnFolderDropped -= SaveFolder;
        GameEvents.OnDayStarted -= CreateFolders;
    }

    public void CreateFolders(List<GameDataSO> games)
    {
        ClearFolder();
        for (int i = 0; i < games.Count; i++)
        {
            CreateFolder(games[i]);
        }
        
        _currentFolder = _foldersNotRatted[_foldersNotRatted.Count - 1];
        _foldersNotRatted.RemoveAt(_foldersNotRatted.Count - 1);
        _currentFolder.AbleInteraction();
    }
    
    public void CreateFolder(GameDataSO gameData)
    {
        GameObject folderGO = Instantiate(_folderPrefab, _interactableWorld);
        RectTransform folderRT = folderGO.GetComponent<RectTransform>();
        folderRT.anchoredPosition = _remainFoldersPosition.transform.localPosition;

        Folder folderComponent = folderGO.GetComponent<Folder>();
        CurrentFolder = folderComponent;
        folderComponent.Initialize(gameData);

        folderComponent.DisableInteraction();
        _foldersNotRatted.Add(folderComponent);
    }

    public void ClearFolder()
    {
        if (CurrentFolder != null)
        {
            Destroy(CurrentFolder.gameObject);
        }
    }
    
    public void CreateItemsForGame(GameDataSO gameData)
    {
        Transform canvas = FindFirstObjectByType<Canvas>().transform;

        if (gameData != null)
        {
            // Instantiate Photos
            if (_photoPrefab != null && gameData.photoSprites != null)
            {
                foreach (Sprite photoSprite in gameData.photoSprites)
                {
                    GameObject photoGO = Instantiate(_photoPrefab, canvas);
                    SetupItem(photoGO, _maxPhotoSize);
                    photoGO.GetComponent<Photo>().Initialize(photoSprite);
                    photoGO.SetActive(false);
                    CurrentFolder.AddDocumentation(photoGO);

                }
            }
            // Instantiate Document
            if (_documentPrefab != null)
            {
                foreach (DocumentDataSO documentData in gameData.documents)
                {
                    if(documentData == null) continue;
                    
                    GameObject docGO = Instantiate(_documentPrefab, canvas);
                    SetupItem(docGO, _maxDocumentSize);
                    docGO.GetComponent<Document>().Initialize(documentData, gameData);
                    docGO.SetActive(false);
                    CurrentFolder.AddDocumentation(docGO);
                }
            }
        }
    }

    private void SetupItem(GameObject obj, Vector2 maxSize)
    {
        RectTransform rt = obj.GetComponent<RectTransform>();
        ConstrainSize(rt, maxSize);
        rt.localScale = Vector3.one;
        obj.transform.SetAsLastSibling();
    }

    private void ConstrainSize(RectTransform rt, Vector2 maxSize)
    {
        Image image = rt.GetComponent<Image>();
        if (image != null)
        {
            image.SetNativeSize();
        }

        float widthRatio = maxSize.x / rt.sizeDelta.x;
        float heightRatio = maxSize.y / rt.sizeDelta.y;
        float ratio = Mathf.Min(widthRatio, heightRatio, 1f);

        rt.sizeDelta *= ratio;
    }

    public void SaveFolder()
    {
        RectTransform folderRT = _currentFolder.GetComponent<RectTransform>();
        RectTransform detectFolderRT = _detectFolder.GetComponent<RectTransform>();

        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, detectFolderRT.position);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            folderRT.parent as RectTransform,
            screenPoint,
            null,
            out Vector2 localPoint
        );
        folderRT.anchoredPosition = localPoint;
        int detectFolderIndex = _detectFolder.transform.GetSiblingIndex();
        folderRT.SetSiblingIndex(detectFolderIndex + 1 + _foldersRatted.Count);

        _currentFolder.DisableInteraction();
        _foldersRatted.Add(_currentFolder);
        _gamesWellRated.Add(_currentFolder.IsApproved().Equals(_currentFolder.gameData.isCensored));

        Destroy(_currentFolder.GetComponent<Folder>());
        if (_foldersNotRatted.Count == 0)
        {
            GameEvents.OnTimeFinished?.Invoke(false);
            return;
        }

        _currentFolder = _foldersNotRatted[_foldersNotRatted.Count - 1];
        _foldersNotRatted.RemoveAt(_foldersNotRatted.Count - 1);
        _currentFolder.AbleInteraction();
        _currentFolder.transform.SetAsLastSibling();
    }
    
    public Folder GetCurrentFolder()
    {
        return _currentFolder;
    }
    
    public List<bool> GetGamesWellRated()
    {
        return _gamesWellRated;
    }
}
