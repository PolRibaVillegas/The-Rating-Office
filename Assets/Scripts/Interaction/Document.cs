using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class Document : InteractableObject
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI companyText;
    [SerializeField] private TextMeshProUGUI descriptionText;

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
        }
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        base.OnEndDrag(eventData);
        GameEvents.TriggerObjectDropped();
    }
}