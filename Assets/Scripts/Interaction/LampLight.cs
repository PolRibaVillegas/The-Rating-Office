using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class LampLight : MonoBehaviour
{
    private Image _image;

    private void OnEnable()
    {
        GameEvents.SwitchLamp += (isOn) => SwitchLamp(isOn);
    }

    private void OnDisable()
    {
        GameEvents.SwitchLamp -= (isOn) => SwitchLamp(isOn);
    }

    private void Awake()
    {
        _image = GetComponent<Image>();
        _image.enabled = false;
    }

    private void SwitchLamp(bool isOn)
    {
        _image.enabled = isOn;
    }
}
