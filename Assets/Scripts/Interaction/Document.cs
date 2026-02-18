using UnityEngine;

public class Document : InteractableObject
{
    [SerializeField] private DocumentDataSO _data;

    public void Initialize(DocumentDataSO data)
    {
        _data = data;
    }

    protected override void OnDoubleClick()
    {
        InspectionManager.Instance.OpenDocument(_data);
    }
}