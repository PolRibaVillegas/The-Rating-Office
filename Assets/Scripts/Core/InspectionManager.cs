using UnityEngine.UI;
using UnityEngine;
using UnityEngine.InputSystem;

public class InspectionManager : MonoBehaviour
{
    public static InspectionManager instance { get; private set; }

    [Header("UI Containers")]
    [SerializeField] private GameObject blackMask;

    private InteractableObject currentInspectedObject;
    private Transform lastParent;
    private Vector3 originalScale;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            blackMask.SetActive(false);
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
        blackMask.SetActive(true);
    }
    
    public void FinishInspection()
    {
        blackMask.SetActive(false);
        
        currentInspectedObject.transform.SetParent(lastParent);
        currentInspectedObject.transform.localScale = originalScale;
        currentInspectedObject.transform.localPosition = originalPosition;
        currentInspectedObject.transform.localRotation = originalRotation;
        
        currentInspectedObject.isBeingInspected = false;
    }
}