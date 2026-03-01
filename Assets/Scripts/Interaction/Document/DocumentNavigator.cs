public class DocumentNavigator
{
    private DocumentDataSO _data;
    private int _currentPageIndex = 0;
    
    public int TotalPages => _data.pages.Length;
    public int CurrentPageIndex => _currentPageIndex;
    
    public DocumentNavigator(DocumentDataSO data)
    {
        _data = data;
        _currentPageIndex = 0;
    }
    
    public string GetCurrentPageDescription() => _data.pages[_currentPageIndex];
    
    public string PeekNextPage() => _currentPageIndex + 1 < TotalPages ? _data.pages[_currentPageIndex + 1] : "";
    
    public bool NextPage()
    {
        if (_currentPageIndex < TotalPages - 1)
        {
            _currentPageIndex++;
            return true;
        }
        return false;
    }
    
    public bool PreviousPage()
    {
        if (_currentPageIndex > 0)
        {
            _currentPageIndex--;
            return true;
        }
        return false;
    }
    
    public bool NextDoublePage()
    {
        if (_currentPageIndex + 2 < TotalPages)
        {
            _currentPageIndex += 2;
            return true;
        }
        else if (_currentPageIndex + 1 < TotalPages)
        {
            _currentPageIndex++;
            return true;
        }
        return false;
    }

    public bool PreviousDoublePage()
    {
        if (_currentPageIndex - 2 >= 0)
        {
            _currentPageIndex -= 2;
            return true;
        }
        else if (_currentPageIndex > 0)
        {
            _currentPageIndex--;
            return true;
        }
        return false;
    }
}