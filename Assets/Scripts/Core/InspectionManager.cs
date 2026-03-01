using UnityEngine.UI;
using UnityEngine;
using UnityEngine.InputSystem;

public class InspectionManager : MonoBehaviour
{
    public static InspectionManager instance { get; private set; }

    [Header("Document Prefab")]
    [SerializeField] private GameObject documentDisplayPrefab;

    private InteractableObject currentInspectedObject;
    private DocumentDisplay currentDocumentDisplay;
    private Transform lastParent;
    private Vector3 originalScale;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    
    private Image blackMask;
    
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            blackMask = GetComponent<Image>();
            blackMask.enabled = false;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        GameEvents.OnObjectInspected += InspectObject;
    }

    private void OnDisable()
    {
        GameEvents.OnObjectInspected -= InspectObject;
    }

    private void Update()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            FinishInspection();
        }
    }

    public void InspectObject(InteractableObject objectToInspect)
    {
        currentInspectedObject = objectToInspect;
        Transform inspectedObject = objectToInspect.transform;
        
        lastParent = inspectedObject.parent;
        originalScale = inspectedObject.localScale;
        originalPosition = inspectedObject.localPosition;
        originalRotation = inspectedObject.localRotation;
        
        inspectedObject.SetParent(transform.parent);
        inspectedObject.SetAsLastSibling();
        inspectedObject.localPosition = Vector3.zero;
        inspectedObject.localRotation = Quaternion.identity;
        inspectedObject.localScale = Vector3.one * 2f;
        
        objectToInspect.isBeingInspected = true;
        blackMask.enabled = true;
    }

    public void OpenDocument(DocumentDataSO documentData, GameDataSO gameData)
    {
        CloseCurrentDocument();

        GameObject docDisplayGO = Instantiate(documentDisplayPrefab, transform);
        currentDocumentDisplay = docDisplayGO.GetComponent<DocumentDisplay>();
        currentDocumentDisplay.Initialize(documentData, gameData);

        blackMask.enabled = true;
        GameEvents.OnObjectInspected?.Invoke(currentInspectedObject);
    }
    
    public void FinishInspection()
    {
        blackMask.enabled = false;
        
        if (currentInspectedObject != null)
        {
            currentInspectedObject.transform.SetParent(lastParent);
            currentInspectedObject.transform.localScale = originalScale;
            currentInspectedObject.transform.localPosition = originalPosition;
            currentInspectedObject.transform.localRotation = originalRotation;
            currentInspectedObject.isBeingInspected = false;
        }

        CloseCurrentDocument();
    }

    private void CloseCurrentDocument()
    {
        if (currentDocumentDisplay != null)
        {
            Destroy(currentDocumentDisplay.gameObject);
            currentDocumentDisplay = null;
        }
    }
}