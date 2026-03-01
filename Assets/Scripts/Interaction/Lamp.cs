using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class Lamp : MonoBehaviour, IPointerClickHandler
{
    private Image _image;
    private Light2D _light;

    private void Awake()
    {
        _image = GetComponent<Image>();
        _image.alphaHitTestMinimumThreshold = 0.1f;
        _light = GetComponentInChildren<Light2D>();
        _light.enabled = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        _light.enabled = !_light.enabled;
        GameEvents.SwitchLamp?.Invoke();
        Debug.Log("Lamp switched: " + _light.enabled);
    }
}
