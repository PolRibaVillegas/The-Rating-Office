using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Stamp : InteractableObject
{
    protected override bool bringToFrontOnInteract => true;
    
    [SerializeField] public bool isApproved;
    [SerializeField] public Sprite inkSprite;
    
    [SerializeField] private Vector2 _originalPosition;
    
    [SerializeField] private Sprite _lampOffSprite;
    [SerializeField] private Sprite _lampOnSprite;

    private void OnEnable()
    {
        GameEvents.SwitchLamp += SwitchSprite;
    }

    private void OnDisable()
    {
        GameEvents.SwitchLamp -= SwitchSprite;
    }
    
    public override void Awake()
    {
        base.Awake();
        _originalPosition = _rectTransform.anchoredPosition;
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        base.OnBeginDrag(eventData);
        GameEvents.OnStampPicked?.Invoke();
    }
    
    public override void OnEndDrag(PointerEventData eventData)
    {
        base.OnEndDrag(eventData);
        StartCoroutine(_rectTransform.MoveSmooth(_originalPosition, 0.5f));
    }
    
    private void SwitchSprite(bool isOn)
    {
        _image.sprite = isOn ? _lampOnSprite : _lampOffSprite;
    }
}
