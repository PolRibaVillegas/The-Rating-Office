using UnityEngine;
using TMPro;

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
            nameText.ForceMeshUpdate();
            companyText.text = data.companyName;
            companyText.ForceMeshUpdate();
            descriptionText.text = data.description;
            descriptionText.ForceMeshUpdate();
        }
    }

    protected override void OnDoubleClick()
    {
        InspectionManager.Instance.OpenDocument();
    }
}