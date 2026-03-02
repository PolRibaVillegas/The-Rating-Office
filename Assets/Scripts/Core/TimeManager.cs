using UnityEngine;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    [SerializeField] private float _dayDuration = 60f*8f; // Duration of day in seconds (8 minutes)
    private float _currentTime = 0f;

    private bool _timeRunning = false;

    [SerializeField] private Image _lightOverlay;
    [SerializeField] private float _initialTransparency = 0.2f;
    [SerializeField] private float _finalTransparency = 1f;
    
    [SerializeField] private Clock _clock;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Color overlayColor = _lightOverlay.color;
        overlayColor.a = _initialTransparency;
        _lightOverlay.color = overlayColor;
    }

    void Update()
    {
        if (_timeRunning)
        {
            _currentTime += Time.deltaTime;
            float lerpValue = Mathf.Clamp01(_currentTime / _dayDuration);
            Color overlayColor = _lightOverlay.color;
            overlayColor.a = Mathf.Lerp(_initialTransparency, _finalTransparency, lerpValue);
            _lightOverlay.color = overlayColor;
            if (_currentTime >= _dayDuration)
            {
                _currentTime = 0f;
                EndDay();
            }
            UpdateClockUI();
        }
    }
    
    public void RunTime()
    {
        _timeRunning = true;
    }

    public void PauseTime()
    {
        _timeRunning = false;
    }

    private void EndDay()
    {
        _timeRunning = false;
        GameEvents.OnTimeFinished?.Invoke(true);
    }

    private void UpdateClockUI()
    {
        int hour = Mathf.FloorToInt(_currentTime / 60f);
        int min = Mathf.FloorToInt(_currentTime % 60f);
        
        _clock.UpdateTime(hour, min);
    }
}
