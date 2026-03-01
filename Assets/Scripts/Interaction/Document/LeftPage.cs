using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class LeftPage : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI pageNumberText;

    private DocumentDisplay _documentDisplay;

    public void Initialize(string description, int pageNumber, int totalPages, DocumentDisplay documentDisplay)
    {
        _documentDisplay = documentDisplay;
        descriptionText.text = description;
        pageNumberText.text = $"{pageNumber} / {totalPages}";
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        _documentDisplay.PreviousPage();
    }
}