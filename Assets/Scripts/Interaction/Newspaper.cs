using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Newspaper : InteractableObject
{
    [SerializeField] private Sprite[] newspaperSprites;

    protected override bool bringToFrontOnInteract => false;

    private int _currentIndex;
    private bool _isShowingNewspaper;

    public override void OnPointerClick(PointerEventData eventData)
    {
        if (!isBeingInspected)
        {
            int day = GameManager.Instance.GetCurrentDay();
            _currentIndex = Mathf.Clamp(day - 1, 0, newspaperSprites.Length - 1);
            ShowCurrentSprite();
            GameEvents.OnNewspaperInspected?.Invoke();
        }
    }

    private void Update()
    {
        if (!_isShowingNewspaper) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (_currentIndex > 0)
            {
                _currentIndex--;
                ShowCurrentSprite();
            }
        }
        else if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            _isShowingNewspaper = false;
            InspectionManager.instance.FinishInspection();
        }
    }

    private void ShowCurrentSprite()
    {
        _isShowingNewspaper = true;
        InspectionManager.instance.DisplayPhoto(newspaperSprites[_currentIndex]);
    }

    public override void OnBeginDrag(PointerEventData eventData) { }
    public override void OnDrag(PointerEventData eventData) { }
    public override void OnEndDrag(PointerEventData eventData) { }
}
