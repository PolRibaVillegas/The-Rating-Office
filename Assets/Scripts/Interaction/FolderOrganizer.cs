using UnityEngine;
using UnityEngine.UI;

public class FolderOrganizer : MonoBehaviour
{
    [SerializeField] private Sprite _lampOffSprite;
    [SerializeField] private Sprite _lampOnSprite;
    private Image _image;

    private void OnEnable()
    {
        GameEvents.SwitchLamp += (isOn) => SwitchSprite(isOn);
    }

    private void OnDisable()
    {
        GameEvents.SwitchLamp -= (isOn) => SwitchSprite(isOn);
    }

    private void Awake()
    {
        _image = GetComponent<Image>();
        _image.sprite = _lampOffSprite;
    }
    
    private void SwitchSprite(bool isOn)
    {
        _image.sprite = isOn ? _lampOnSprite : _lampOffSprite;
    }
}
