using UnityEngine;

public class BookView : MonoBehaviour
{
    [SerializeField] private Transform leftPageContainer;
    [SerializeField] private Transform rightPageContainer;

    private DocumentDataSO _documentData;
    private GameDataSO _gameData;
    private DocumentNavigator _navigator;
    private GameObject _leftPagePrefab;
    private GameObject _rightPagePrefab;
    
    private GameObject _leftPage;
    private GameObject _rightPage;
    private DocumentDisplay _documentDisplay;

    public void Initialize(DocumentDataSO documentData, GameDataSO gameData, 
        DocumentNavigator navigator, GameObject leftPagePrefab, GameObject rightPagePrefab)
    {
        _documentData = documentData;
        _gameData = gameData;
        _navigator = navigator;
        _leftPagePrefab = leftPagePrefab;
        _rightPagePrefab = rightPagePrefab;
        
        if (_documentDisplay == null)
            _documentDisplay = GetComponentInParent<DocumentDisplay>();
        
        ShowPages();
    }

    private void ShowPages()
    {
        ClearPages();
        
        _leftPage = Instantiate(_leftPagePrefab, leftPageContainer);
        LeftPage leftPageComponent = _leftPage.GetComponent<LeftPage>();
        leftPageComponent.Initialize(
            _navigator.GetCurrentPageDescription(),
            _navigator.CurrentPageIndex + 1,
            _navigator.TotalPages,
            _documentDisplay
        );

        if (_navigator.CurrentPageIndex + 1 < _navigator.TotalPages)
        {
            _rightPage = Instantiate(_rightPagePrefab, rightPageContainer);
            RightPage rightPageComponent = _rightPage.GetComponent<RightPage>();
            rightPageComponent.Initialize(
                _navigator.PeekNextPage(),
                _navigator.CurrentPageIndex + 2,
                _navigator.TotalPages,
                _documentDisplay
            );
        }
    }

    private void ClearPages()
    {
        if (_leftPage != null) Destroy(_leftPage);
        if (_rightPage != null) Destroy(_rightPage);
    }

    private void OnDisable()
    {
        ClearPages();
    }
}