using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using Random = UnityEngine.Random;

public class Folder : InteractableObject, IDropHandler
{
    [Header("Visual Configuration")]
    [SerializeField] private Sprite _closedSprite;
    [SerializeField] private Sprite _openSprite;
    [SerializeField] private Image stampInk;

    [Header("Opening Animation")]
    [SerializeField] private float _spreadRadius = 300f;
    [SerializeField] private float _moveDuration = 0.5f;

    protected override bool bringToFrontOnInteract => false;
    
    private Image _image;
    [SerializeField] private List<GameObject> _items = new ();
    [SerializeField] private Vector3 _containedItemsPos = new (800, 0, 0);
    private int _itemsToContain;
    private bool _isOpen;
    private bool _hasBeenOpened;

    [SerializeField] public GameDataSO gameData;
    [SerializeField] private bool _isApproved;
    private bool _isRatted;
    
    public override void Awake()
    {
        base.Awake();
        _image = GetComponent<Image>();
        _image.sprite = _closedSprite;
        transform.SetAsLastSibling();
        stampInk.enabled = false;
    }

    public void Initialize(GameDataSO gameData)
    {
        this.gameData = gameData;
        FolderManager.Instance.CreateItemsForGame(gameData);
        _itemsToContain = _items.Count;
    }
    
    void OnDestroy()
    {
        if (_items == null) return;

        foreach (var item in _items)
        {
            if (item != null)
            {
                Destroy(item);
            }
        }
    }
    protected override void OnDoubleClick()
    {
        if (_isOpen && _itemsToContain > _items.Count)
        {
            return;
        }
        
        _isOpen = !_isOpen;
        _image.sprite = _isOpen ? _openSprite : _closedSprite;
        _image.SetNativeSize();

        if (_isOpen)
        {
            _hasBeenOpened = true;
            Open();
            GameEvents.TriggerFolderOpened();
        }
        else
        {
            Close();
            GameEvents.TriggerFolderClosed();
        }
    }

    private void Open()
    {
        var itemsCopy = new List<GameObject>(_items);
        foreach (var item in itemsCopy)
        {
            ReleaseItem(item);
        }
    }

    private void Close()
    {
        if (_items == null) return;

        foreach (var item in _items)
        {
            item.SetActive(false);
        }
    }
    
    public void AddDocumentation(GameObject documentation)
    {
        if (!documentation.TryGetComponent<InteractableObject>(out var interactable))
            return;
        
        documentation.transform.SetParent(transform);
        documentation.transform.localPosition = _containedItemsPos;
        documentation.transform.SetAsLastSibling();
        _items.Add(documentation.gameObject);
        
        interactable.SetContained(true);
        interactable.OnContainedClicked += () => ReleaseItem(documentation);
    }
    
    private void ReleaseItem(GameObject item)
    {
        Vector2 initialPos = GetComponent<RectTransform>().anchoredPosition;

        if (!_items.Contains(item)) return;

        _items.Remove(item);
        item.SetActive(true);
        item.transform.SetParent(transform.parent);
        item.transform.SetAsLastSibling();

        if (item.TryGetComponent<InteractableObject>(out var interactable))
            interactable.SetContained(false);
        
        RectTransform rt = item.GetComponent<RectTransform>();
        rt.anchoredPosition = initialPos;
            
        // Random rotation
        item.transform.rotation = Quaternion.Euler(0, 0, Random.Range(-15f, 15f));

        // Spread objects
        Vector2 targetPos = initialPos + Random.insideUnitCircle * _spreadRadius;
        StartCoroutine(rt.MoveSmooth(targetPos, _moveDuration));
        
        GameEvents.TriggerObjectDropped();
    }
    
    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        if (dropped == null) return;

        if (dropped.TryGetComponent<Document>(out var document) ||
            dropped.TryGetComponent<Photo>(out var photo))
        {
            AddDocumentation(dropped);
            return;
        }

        if (dropped.TryGetComponent<Stamp>(out var stamp) && !_isOpen && _hasBeenOpened)
        {
            _isRatted = true;
            _isApproved = stamp.isApproved;
            stampInk.sprite = stamp.inkSprite;
            stampInk.SetNativeSize();
            stampInk.enabled = true;
        }
    }
    
    public bool IsRatted() => _isRatted;
    public bool IsApproved() => _isApproved;
}