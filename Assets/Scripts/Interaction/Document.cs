using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class Document : InteractableObject
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI companyText;
    [SerializeField] private TextMeshProUGUI descriptionText;

    public void Awake()
    {
        base.Awake();
        nameText.enabled = false;
        companyText.enabled = false;
        descriptionText.enabled = false;
    }
    
    public void Initialize()
    {
        GameDataSO data = GameManager.Instance.CurrentGame;

        if (data != null) {
            nameText.text = data.gameTitle;
            companyText.text = data.companyName;
            descriptionText.text = data.description;
        }
    }

    protected override void OnDoubleClick()
    {
        //InspectionManager.Instance.OpenDocument();
        if (!isBeingInspected)
        {
            GameEvents.OnObjectInspected(this);
            isBeingInspected = true;
            nameText.enabled = true;
            companyText.enabled = true;
            descriptionText.enabled = true;
        }
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        base.OnEndDrag(eventData);
        GameEvents.TriggerObjectDropped();
    }
}