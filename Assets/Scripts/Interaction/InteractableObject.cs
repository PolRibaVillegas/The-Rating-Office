using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InteractableObject : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    private Canvas _canvas;
    private RectTransform _rectTransform;
    private CanvasGroup _canvasGroup;

    private float _lastClickTime;
    private const float DOUBLE_CLICK_TIME = 0.3f;

    public virtual void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _canvas = GetComponentInParent<Canvas>();
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Doble Click Detection
        float timeSinceLastClick = Time.time - _lastClickTime;
        if (timeSinceLastClick <= DOUBLE_CLICK_TIME)
        {
            OnDoubleClick();
        }
        _lastClickTime = Time.time;

        // Set it as last child to be rendered on top of UI
        transform.SetAsLastSibling();
    }

    protected virtual void OnDoubleClick()
    {
        Debug.Log("Inspecting object...");
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _canvasGroup.blocksRaycasts = false;
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        _rectTransform.anchoredPosition += eventData.delta / _canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _canvasGroup.blocksRaycasts = true;
    }
}