using UnityEngine;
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
        InspectionManager.Instance.OpenPhoto(_image.sprite);
    }
}