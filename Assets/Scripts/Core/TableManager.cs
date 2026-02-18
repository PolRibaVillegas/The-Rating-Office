using UnityEngine;
using UnityEngine.UI;

public class TableManager : MonoBehaviour
{
    public static TableManager Instance { get; private set; }

    [Header("Table Configuration")]
    [SerializeField] private RectTransform _ratingZone;
    [SerializeField] private float _padding = 50f;

    [Header("Prefabs")]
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

    public void SpawnGameObjects(GameDataSO data)
    {
        Transform canvas = _ratingZone.parent;

        GameObject doc = Instantiate(_documentPrefab, canvas);
        SetupObject(doc, data.documentData, _maxDocumentSize);

        foreach (Sprite photoSprite in data.photoSprites)
        {
            GameObject photo = Instantiate(_photoPrefab, canvas);
            photo.GetComponent<Photo>().Initialize(photoSprite);
            SetupObject(photo, null, _maxPhotoSize);
        }
    }

    private void SetupObject(GameObject obj, DocumentDataSO data, Vector2 maxSize)
    {
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.localScale = Vector3.one;
        rt.GetComponent<Image>().SetNativeSize();
        ConstrainSize(rt, maxSize);
        rt.anchoredPosition = _ratingZone.anchoredPosition + GetRandomPointInZone();

        if (data != null)
        {
            obj.GetComponent<Document>().Initialize(data);
        }

        obj.transform.SetAsLastSibling();
        ApplyRandomOffset(obj.transform);
    }

    private void ConstrainSize(RectTransform rt, Vector2 maxSize)
    {
        float widthRatio = maxSize.x / rt.sizeDelta.x;
        float heightRatio = maxSize.y / rt.sizeDelta.y;
        float ratio = Mathf.Min(widthRatio, heightRatio, 1f);

        rt.sizeDelta *= ratio;
    }

    private Vector2 GetRandomPointInZone()
    {
        float w = (_ratingZone.rect.width / 2) - _padding;
        float h = (_ratingZone.rect.height / 2) - _padding;

        float x = Random.Range(-w, w);
        float y = Random.Range(-h, h);

        return new Vector2(x, y);
    }

    private void ApplyRandomOffset(Transform t)
    {
        t.rotation = Quaternion.Euler(0, 0, Random.Range(-15f, 15f));
    }
}
