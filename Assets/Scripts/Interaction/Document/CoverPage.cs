using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class CoverPage : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI companyText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI pageNumberText;

    private DocumentDisplay _documentDisplay;

    public void Initialize(DocumentDisplay documentDisplay, string title, string company, string description, int pageNumber, int totalPages)
    {
        _documentDisplay = documentDisplay;
        titleText.text = title;
        companyText.text = company;
        descriptionText.text = description;
        pageNumberText.text = $"{pageNumber} / {totalPages}";
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        _documentDisplay.NextPage();
    }
}