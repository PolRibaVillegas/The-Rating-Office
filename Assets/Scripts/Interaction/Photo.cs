using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Photo : InteractableObject
{
    public void Initialize(Sprite sprite)
    {
        _image.sprite = sprite;
    }

    protected override void OnDoubleClick()
    {
        if (!isBeingInspected)
        {
            GameEvents.OnPhotoInspected?.Invoke();
            InspectionManager.instance.DisplayPhoto(_image.sprite);
        }
    }
    
    public override void OnEndDrag(PointerEventData eventData)
    {
        base.OnEndDrag(eventData);
        GameEvents.OnObjectDropped?.Invoke();

    }
}