using UnityEngine;

public class Credits : MonoBehaviour
{
    [SerializeField] private float _verticalVelocity = 0f;
    private RectTransform _rectTransform;

    void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        _rectTransform.anchoredPosition += Vector2.up * _verticalVelocity * Time.deltaTime;
    }
}
