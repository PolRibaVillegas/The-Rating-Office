using UnityEngine;
using UnityEngine.EventSystems;

public class Stamp : InteractableObject
{
    protected override bool bringToFrontOnInteract => true;
    
    [SerializeField] private bool isApproved;
    [SerializeField] public Sprite inkSprite;
    
    [SerializeField] private Vector2 _originalPosition;
    
    public override void Awake()
    {
        base.Awake();
        _originalPosition = _rectTransform.anchoredPosition;
    }
    
    public override void OnEndDrag(PointerEventData eventData)
    {
        base.OnEndDrag(eventData);
        GameEvents.TriggerOnStampPlaced(isApproved);
        StartCoroutine(_rectTransform.MoveSmooth(_originalPosition, 0.5f));
    }
}
