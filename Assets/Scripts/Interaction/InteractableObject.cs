using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InteractableObject : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    private Canvas _canvas;
    protected RectTransform _rectTransform;
    private CanvasGroup _canvasGroup;
    protected Image _image;
    public event Action OnContainedClicked;
    public bool isContained { get; private set; }
    public bool isBeingInspected { get; set; }

    protected virtual bool bringToFrontOnInteract => true;

    private float _lastClickTime;
    private const float DOUBLE_CLICK_TIME = 0.3f;

    private bool _isBlocked = false;
    
    public virtual void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _canvas = GetComponentInParent<Canvas>();
        _canvasGroup = GetComponent<CanvasGroup>();
        _image = GetComponent<Image>();
        _image.alphaHitTestMinimumThreshold = 0.1f;
    }

    public void SetContained(bool contained)
    {
        isContained = contained;
        if (!contained)
            OnContainedClicked = null;
    }
    
    public void DisableInteraction()
    {
        _canvasGroup.blocksRaycasts = false; 
        _canvasGroup.interactable = false;
        _isBlocked = true;
    }
    
    public void AbleInteraction()
    {
        _canvasGroup.blocksRaycasts = true;
        _canvasGroup.interactable = true;
        _isBlocked = false;
    }
    
    public bool IsBlocked()
    {
        return _isBlocked;
    }
    
    public virtual void OnPointerClick(PointerEventData eventData)
    {
        // Doble Click Detection
        float timeSinceLastClick = Time.time - _lastClickTime;
        if (timeSinceLastClick <= DOUBLE_CLICK_TIME)
        {
            if (isContained)
            {
                OnContainedClicked?.Invoke();
                return;
            }
            OnDoubleClick();
        }
        _lastClickTime = Time.time;

        if(bringToFrontOnInteract)
            transform.SetAsLastSibling();
    }

    protected virtual void OnDoubleClick()
    {
    }

    public virtual void OnBeginDrag(PointerEventData eventData)
    {
        if (isBeingInspected) return;
        if (isContained)
        {
            OnContainedClicked?.Invoke();
            return;
        }
        _canvasGroup.blocksRaycasts = false;
        if(bringToFrontOnInteract)
            transform.SetAsLastSibling();
    }

    public virtual void OnDrag(PointerEventData eventData)
    {
        if (isBeingInspected) return;
        _rectTransform.anchoredPosition += eventData.delta / _canvas.scaleFactor;
    }

    public virtual void OnEndDrag(PointerEventData eventData)
    {
        _canvasGroup.blocksRaycasts = true;
    }
}