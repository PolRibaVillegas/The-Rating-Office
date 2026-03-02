using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Document : InteractableObject
{
    private DocumentDataSO _documentData;
    private GameDataSO _gameData;

    public void Initialize(DocumentDataSO documentData, GameDataSO gameData = null)
    {
        _documentData = documentData;
        _gameData = gameData;
    }

    protected override void OnDoubleClick()
    {
        if (!isBeingInspected)
        {
            isBeingInspected = true;
            GameEvents.OnDocumentInspected?.Invoke();
            InspectionManager.instance.OpenDocument(_documentData, _gameData, this);
        }
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        base.OnEndDrag(eventData);
        GameEvents.OnObjectDropped?.Invoke();
    }
}


