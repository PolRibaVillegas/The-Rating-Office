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
    [SerializeField] private Vector2 _maxDocumentSize = new (250f, 500f);
    [SerializeField] private Vector2 _maxPhotoSize = new (300f, 300f);
    
    [Header("Folder Configuration")]
    [SerializeField] private Transform _interactableWorld;
    [SerializeField] private RectTransform _remainFoldersPosition;

    private List<Folder> _foldersRatted = new List<Folder>();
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

    public void CreateFolders(List<GameDataSO> games)
    {
        ClearFolder();
        for (int i = 0; i < games.Count; i++)
        {
            CreateFolder(games[i]);
        }
    }
    
    public void CreateFolder(GameDataSO gameData)
    {
        GameObject folderGO = Instantiate(_folderPrefab, _interactableWorld);
        RectTransform folderRT = folderGO.GetComponent<RectTransform>();
        folderRT.anchoredPosition = _remainFoldersPosition.transform.localPosition;

        Folder folderComponent = folderGO.GetComponent<Folder>();
        CurrentFolder = folderComponent;
        folderComponent.Initialize(gameData);
        //TODO, afegir les carpetas a la llista per poder gestionar-las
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
                GameObject docGO = Instantiate(_documentPrefab, canvas);
                SetupItem(docGO, _maxDocumentSize);
                docGO.GetComponent<Document>().Initialize(gameData);
                docGO.SetActive(false);
                CurrentFolder.AddDocumentation(docGO);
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
}
