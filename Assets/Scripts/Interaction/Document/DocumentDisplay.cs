using UnityEngine;

public class DocumentDisplay : MonoBehaviour
{
    [SerializeField] private Transform pageContainer;
    [SerializeField] private GameObject coverPagePrefab;
    [SerializeField] private GameObject leftPagePrefab;
    [SerializeField] private GameObject rightPagePrefab;
    
    [SerializeField] private BookView bookView;
    private bool _isInBookView = false;
    
    private DocumentDataSO _documentData;
    private GameDataSO _gameData;
    private DocumentNavigator _navigator;
    private GameObject _currentCoverPage;

    public void Initialize(DocumentDataSO documentData, GameDataSO gameData)
    {
        _documentData = documentData;
        _gameData = gameData;
        _navigator = new DocumentNavigator(documentData);
        _isInBookView = false;
        ShowCoverPage();
    }

    private void ShowCoverPage()
    {
        _isInBookView = false;
        bookView.gameObject.SetActive(false);
        
        if (_currentCoverPage != null)
            Destroy(_currentCoverPage);

        _currentCoverPage = Instantiate(coverPagePrefab, pageContainer);
        CoverPage coverPage = _currentCoverPage.GetComponent<CoverPage>();
        coverPage.Initialize(this, _documentData.title, _gameData.companyName, 
            _navigator.GetCurrentPageDescription(), 1, _documentData.pages.Length);
    }

    private void ShowBookView()
    {
        _isInBookView = true;
        if (_currentCoverPage != null)
            Destroy(_currentCoverPage);

        bookView.gameObject.SetActive(true);
        bookView.Initialize(_documentData, _gameData, _navigator, leftPagePrefab, rightPagePrefab);
    }

    public void NextPage()
    {
        if (_isInBookView)
        {
            if (_navigator.NextDoublePage())
            {
                ShowBookView();
                GameEvents.OnDocumentTurnPage?.Invoke();
            }
        }
        else
        {
            if (_navigator.NextPage())
            {
                ShowBookView();
                GameEvents.OnDocumentTurnPage?.Invoke();
            }
        }
    }


    public void PreviousPage()
    {
        if (_isInBookView)
        {
            if (_navigator.PreviousDoublePage())
            {
                if (_navigator.CurrentPageIndex == 0)
                    ShowCoverPage();
                else
                    ShowBookView();
                GameEvents.OnDocumentTurnPage?.Invoke();
            }
        }
        else
        {
            if (_navigator.PreviousPage())
            {
                if (_navigator.CurrentPageIndex == 0)
                    ShowCoverPage();
                else
                    ShowBookView();
                GameEvents.OnDocumentTurnPage?.Invoke();
            }
        }
    }
}