using UnityEngine.UI;
using UnityEngine;
using UnityEngine.InputSystem;

public class InspectionManager : MonoBehaviour
{
    public static InspectionManager instance { get; private set; }

    [SerializeField] private RectTransform _inspectionLayer;
    [SerializeField] private GameObject documentDisplayPrefab;

    private Image blackMask;
    private RectTransform _objectContainer;
    
    private Image currentPhotoDisplay;
    private DocumentDisplay currentDocumentDisplay;
    private Document currentDocument;
    
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            _objectContainer = _inspectionLayer.GetChild(0).GetComponent<RectTransform>();
            blackMask = _inspectionLayer.GetComponent<Image>();
            blackMask.enabled = false;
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

    public void DisplayPhoto(Sprite photoSprite)
    {
        CloseCurrentInspection();

        // Create a temporary Image in the inspection layer
        GameObject photoDisplayGO = new GameObject("PhotoDisplay");
        photoDisplayGO.transform.SetParent(_objectContainer, false);
        
        currentPhotoDisplay = photoDisplayGO.AddComponent<Image>();
        currentPhotoDisplay.sprite = photoSprite;
        
        // Add AspectRatioFitter to maintain sprite's aspect ratio
        AspectRatioFitter aspectRatioFitter = photoDisplayGO.AddComponent<AspectRatioFitter>();
        aspectRatioFitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        aspectRatioFitter.aspectRatio = (float)photoSprite.texture.width / photoSprite.texture.height;
        
        // Add LayoutElement to limit photo size
        LayoutElement layoutElement = photoDisplayGO.AddComponent<LayoutElement>();
        layoutElement.preferredWidth = 800f;  // Maximum width
        layoutElement.preferredHeight = 600f; // Maximum height
        
        // Center the photo in the inspection layer
        RectTransform rectTransform = photoDisplayGO.GetComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.one * 0.5f;
        rectTransform.anchorMax = Vector2.one * 0.5f;
        rectTransform.pivot = Vector2.one * 0.5f;
        rectTransform.anchoredPosition = Vector2.zero;
        
        blackMask.enabled = true;
    }
    
    public void InspectObject(InteractableObject objectToInspect, float scale = 2f)
    {
        CloseCurrentInspection();
        
        Transform inspectedObject = objectToInspect.transform;
        
        inspectedObject.SetParent(_objectContainer);
        inspectedObject.SetAsLastSibling();
        inspectedObject.localPosition = Vector3.zero;
        inspectedObject.localRotation = Quaternion.identity;
        inspectedObject.localScale = Vector3.one * scale;
        
        objectToInspect.isBeingInspected = true;
        blackMask.enabled = true;
    }

    public void OpenDocument(DocumentDataSO documentData, GameDataSO gameData, Document document = null)
    {
        CloseCurrentInspection();

        currentDocument = document;  // Store reference to reset state later
        
        GameObject docDisplayGO = Instantiate(documentDisplayPrefab, _inspectionLayer);
        currentDocumentDisplay = docDisplayGO.GetComponent<DocumentDisplay>();
        currentDocumentDisplay.Initialize(documentData, gameData);

        blackMask.enabled = true;
    }
    
    public void FinishInspection()
    {
        blackMask.enabled = false;
        
        ClosePhotoDisplay();
        CloseDocumentDisplay();
        
        GameEvents.OnInspectionFinished?.Invoke();
    }

    private void CloseCurrentInspection()
    {
        ClosePhotoDisplay();
        CloseDocumentDisplay();
    }

    private void ClosePhotoDisplay()
    {
        if (currentPhotoDisplay != null)
        {
            Destroy(currentPhotoDisplay.gameObject);
            currentPhotoDisplay = null;
        }
    }

    private void CloseDocumentDisplay()
    {
        if (currentDocumentDisplay != null)
        {
            Destroy(currentDocumentDisplay.gameObject);
            currentDocumentDisplay = null;
        }
        
        if (currentDocument != null)
        {
            currentDocument.isBeingInspected = false;
            currentDocument = null;
        }
    }
}