using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class Lamp : MonoBehaviour, IPointerClickHandler
{
    private Image _image;
    private bool _isOn;

    private void Awake()
    {
        _image = GetComponent<Image>();
        _image.alphaHitTestMinimumThreshold = 0.1f;
        _isOn = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        _isOn = !_isOn;
        GameEvents.SwitchLamp?.Invoke(_isOn);
    }
}
