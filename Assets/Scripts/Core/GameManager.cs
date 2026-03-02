using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using JetBrains.Annotations;
using UnityEngine.UIElements;
using System;

[System.Serializable]
public class DayData
{
    public string dayName;
    public List<GameDataSO> games;
}

public enum SceneNames{
    MainMenu,
    GameCore,
    EndDay,
    IntroductionAnimation
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Data")]
    [SerializeField] private List<DayData> _days;
    [SerializeField] private List<GameDataSO> _todayGames;

    private bool _timeFinished = false;
    private List<bool> _gamesWellRated;
    private int _currentDay = -1;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        GameEvents.OnTimeFinished += EndDay;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        GameEvents.OnTimeFinished -= EndDay;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    public void StartNewGame()
    {
        // Solo cargamos la escena, NO configuramos nada aquí
        SceneManager.LoadScene(SceneNames.IntroductionAnimation.ToString());
    }
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == SceneNames.GameCore.ToString())
        {
            _currentDay++;
            StartDay(_currentDay);
        
            // Ahora sí es seguro llamar a otros managers
            if(TimeManager.Instance != null) TimeManager.Instance.RunTime();
        }
    }
    
    private void StartDay(int day)
    {
        _gamesWellRated = new List<bool>();
        _currentDay = day;
        _todayGames = new List<GameDataSO>(_days[day].games);
        ShuffleGames(_todayGames);
        FolderManager.Instance.CreateFolders(_todayGames);
    }

    private void EndDay(bool timeFinished)
    {
        _timeFinished = timeFinished;
        
        _gamesWellRated = FolderManager.Instance.GetGamesWellRated();
        SceneManager.LoadScene(SceneNames.EndDay.ToString());
    }

    public void ClearDays()
    {
        foreach (DayData day in _days)
        {
            day.games.Clear();
        }
    }

    public void AddGame(int day, GameDataSO game)
    {
        _days[day].games.Add(game);
    }
    
    public List<bool> GetGamesWellRated()
    {
        return _gamesWellRated;
    }
    
    private GameDataSO GetNextGame()
    {
        if (_todayGames != null && _todayGames.Count > 0)
        {
            GameDataSO next = _todayGames[0];
            _todayGames.RemoveAt(0);
            return next;
        }
        return null;
    }

    private void ShuffleGames(List<GameDataSO> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            GameDataSO temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
    }
    
    public bool IsTimeFinished()
    {
        return _timeFinished;
    }
    
    public int GetCurrentDay()
    {
        return _currentDay+1;
    }

    public void ResetGame(){
        _currentDay = -1;
        _timeFinished = false;
        _gamesWellRated = new List<bool>();
        _todayGames = new List<GameDataSO>();
        ClearDays();
        
        //TODO : May games need to be added again
    }
}
