using UnityEngine;
using TMPro;

public class Document : InteractableObject
{
    [SerializeField] private GameDataSO _data;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI companyText;
    [SerializeField] private TextMeshProUGUI descriptionText;


    public void Initialize(GameDataSO data)
    {
        if (data != null) {
            _data = data;
            nameText.text = data.gameTitle;
            nameText.ForceMeshUpdate();
            companyText.text = data.companyName;
            companyText.ForceMeshUpdate();
            descriptionText.text = data.description;
            descriptionText.ForceMeshUpdate();
        }
        else
        {
            Debug.LogWarning("Document initialized with null data.");
        }
    }

    protected override void OnDoubleClick()
    {
        InspectionManager.Instance.OpenDocument(_data);
    }
}