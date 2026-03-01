using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Photo : InteractableObject
{
    private Image _image;

    public void Initialize(Sprite s)
    {
        _image = GetComponent<Image>();
        _image.sprite = s;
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
        GameEvents.TriggerObjectDropped();

    }
}