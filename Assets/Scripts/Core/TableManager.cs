using UnityEngine;
using UnityEngine.UI;

public class TableManager : MonoBehaviour
{
    public static TableManager Instance { get; private set; }

    [Header("Table Configuration")]
    [SerializeField] private RectTransform _actualFolder;

    [Header("Prefabs")]
    [SerializeField] private GameObject _folderPrefab;
    [SerializeField] private GameObject _documentPrefab;
    [SerializeField] private GameObject _photoPrefab;

    [Header("UI Limits")]
    [SerializeField] private Vector2 _maxDocumentSize = new Vector2(400f, 600f);
    [SerializeField] private Vector2 _maxPhotoSize = new Vector2(300f, 300f);

    void Awake()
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

    public void CreateFolder()
    {
        Transform canvas = _actualFolder.parent;

        GameObject folder = Instantiate(_folderPrefab, canvas);
    }

    public void OpenFolder(RectTransform rt)
    {
        GameDataSO data = GameManager.Instance.CurrentGame;

        _actualFolder = rt;
        Transform canvas = _actualFolder.parent;

        GameObject doc = Instantiate(_documentPrefab, canvas);
        SetupObject(doc, _maxDocumentSize);

        foreach (Sprite photoSprite in data.photoSprites)
        {
            GameObject photo = Instantiate(_photoPrefab, canvas);
            photo.GetComponent<Photo>().Initialize(photoSprite);
            SetupObject(photo, _maxPhotoSize);
        }
    }

    private void SetupObject(GameObject obj, Vector2 maxSize)
    {
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.localScale = Vector3.one;
        rt.GetComponent<Image>().SetNativeSize();
        ConstrainSize(rt, maxSize);
        rt.anchoredPosition = _actualFolder.anchoredPosition;
        obj.transform.SetAsLastSibling();
        ApplyRandomOffset(obj.transform);
        //StartCourutine()
    }

    private void ConstrainSize(RectTransform rt, Vector2 maxSize)
    {
        float widthRatio = maxSize.x / rt.sizeDelta.x;
        float heightRatio = maxSize.y / rt.sizeDelta.y;
        float ratio = Mathf.Min(widthRatio, heightRatio, 1f);

        rt.sizeDelta *= ratio;
    }

    private void ApplyRandomOffset(Transform t)
    {
        t.rotation = Quaternion.Euler(0, 0, Random.Range(-15f, 15f));
    }
}
