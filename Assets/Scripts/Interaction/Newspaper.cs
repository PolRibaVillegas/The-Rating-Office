using UnityEngine;
using UnityEngine.EventSystems;

public class Newspaper : InteractableObject
{
    [SerializeField] private Sprite[] newspaperSprites;

    protected override bool bringToFrontOnInteract => false;

    protected override void OnDoubleClick()
    {
        if (!isBeingInspected)
        {
            GameEvents.OnNewspaperInspected?.Invoke();
            InspectionManager.instance.InspectObject(this);
        }
    }

    public override void OnEndDrag(PointerEventData eventData) {}
}
