using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PhotoFrame : MonoBehaviour
{
    [SerializeField] private Sprite[] _sprites;
    private Image _image;

    private void OnEnable()
    {
        GameEvents.OnDayStarted += OnDayStarted;
    }

    private void OnDisable()
    {
        GameEvents.OnDayStarted -= OnDayStarted;
    }

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    private void OnDayStarted(List<GameDataSO> games)
    {
        int day = GameManager.Instance.GetCurrentDay() - 1;
        
        switch (day) {
            case 2:
            case 3: _image.sprite = _sprites[1]; break;
            default: _image.sprite = _sprites[0]; break;
        }     
    }
}
