using System;
using TMPro;
using UnityEngine;

public class Clock : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _clockText;

    public void UpdateTime(int hour, int min)
    {
        _clockText.text = (8 + hour).ToString("00") + ":" + min.ToString("00");
    }
}
