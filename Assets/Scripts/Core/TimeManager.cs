using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    [SerializeField] private float _dayDuration = 60f*8f; // Duration of day in seconds (8 minutes)
    private float _currentTime = 0f; // Current time in seconds

    private bool _timeRunning = false;

    [SerializeField] private GameObject _clockPrefab; // Prefab for the clock UI element
    [SerializeField] private Transform _clockParent;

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
        this._clockPrefab = Instantiate(this._clockPrefab, this._clockParent);
    }

    void Update()
    {
        if (_timeRunning)
        {
            _currentTime += Time.deltaTime;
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
        GameManager.Instance.changeScene("EndDayScene");
    }

    private void UpdateClockUI()
    {
        // TODO, si pots actualitzar el text del rellotge dijital fent servir textmesh pro per ejemple.
        // els segons serien minuts i els minuts serien hores.
        int min = Mathf.FloorToInt(_currentTime / 60f);
        int sec = Mathf.FloorToInt(_currentTime % 60f);
        // Aquí podríes actualizar el text del clock en el format "HH:MM"
    }
}
