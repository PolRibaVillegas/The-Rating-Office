using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Clock : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _clockText;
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

    public void UpdateTime(int hour, int min)
    {
        _clockText.text = (8 + hour).ToString("00") + ":" + min.ToString("00");
    }
    
    private void SwitchSprite(bool isOn)
    {
        _image.sprite = isOn ? _lampOnSprite : _lampOffSprite;
    }
}
