using UnityEngine.UI;
using UnityEngine;
using UnityEngine.InputSystem;

public class InspectionManager : MonoBehaviour
{
    public static InspectionManager Instance { get; private set; }

    [Header("UI Containers")]
    [SerializeField] private GameObject documentMask;
    [SerializeField] private GameObject photoMask;

    [Header("Spawn Points")]
    [SerializeField] private Transform documentContainer;
    [SerializeField] private Transform photoContainer;

    [Header("Prefabs")]
    [SerializeField] private GameObject documentPrefab;
    [SerializeField] private GameObject photoPrefab;

    private GameObject currentInspectedObject;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            documentMask.SetActive(false);
            photoMask.SetActive(false);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            FinishInspection();
        }
    }
    public void OpenDocument(GameDataSO data)
    {
        if (data == null) return;

        CleanContainer();

        currentInspectedObject = Instantiate(documentPrefab, documentContainer);

        currentInspectedObject.transform.localScale = new Vector3(0.35f, 0.35f, 0.35f);

        currentInspectedObject.GetComponent<Document>().Initialize(data);

        documentMask.SetActive(true);
    }

    public void OpenPhoto(Sprite sprite)
    {
        if (sprite == null) return;

        CleanContainer();

        currentInspectedObject = Instantiate(photoPrefab, photoContainer);
        
        currentInspectedObject.transform.localScale = new Vector3(6f, 6f, 6f);
        currentInspectedObject.GetComponent<Image>().SetNativeSize();

        currentInspectedObject.GetComponent<Photo>().Initialize(sprite);

        photoMask.SetActive(true);
    }

    public void FinishInspection()
    {
        documentMask.SetActive(false);
        photoMask.SetActive(false);
        CleanContainer();
    }

    private void CleanContainer()
    {
        if (currentInspectedObject != null)
        {
            Destroy(currentInspectedObject);
        }
    }
}
