using UnityEngine;

public class Folder : InteractableObject
{
    [Header("Game Data")]
    [SerializeField] private GameDataSO _gameData;

    private bool _isOpen = false;

    public void Initialize(GameDataSO data)
    {
        _gameData = data;
        _isOpen = false;
    }

    protected override void OnDoubleClick()
    {
        if (_isOpen) return;

        Debug.Log("Opening the folder of the game: " + _gameData.gameTitle);

        GameManager.Instance.OpenFolder(_gameData);

        _isOpen = true;

        gameObject.SetActive(false); 
    }
}