using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class Folder : InteractableObject
{
    [Header("Visual Configuration")]
    [SerializeField] private Sprite _closedSprite;
    [SerializeField] private Sprite _openSprite;
    [SerializeField] private Vector2 _openFixedPosition = new Vector2(-600, 300);
    [SerializeField] private float _moveDuration = 0.5f;

    private Image _image;
    private List<GameObject> _collectedElements = new List<GameObject>();
    private int _totalElementsToCollect = 0;

    private bool _isOpen = false;

    public void Awake()
    {
        base.Awake();
        _image = GetComponent<Image>();
        _rectTransform = GetComponent<RectTransform>();

        CloseFolder();
    }

    protected override void OnDoubleClick()
    {
        if (_isOpen) return;

        _isOpen = true;
        UpdateSprite();
        StartCoroutine(_rectTransform.MoveSmooth(_openFixedPosition, _moveDuration));

        TableManager.Instance.OpenFolder(_rectTransform);
    }

    public void CloseFolder()
    {
        _isOpen = false;
        UpdateSprite();
    }

    private void UpdateSprite()
    {
        _image.sprite = (_isOpen) ? _openSprite : _closedSprite;
        _image.SetNativeSize();
    }
}