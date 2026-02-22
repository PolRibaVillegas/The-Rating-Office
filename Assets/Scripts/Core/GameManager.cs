using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

[System.Serializable]
public class DayData
{
    public string dayName;
    public List<GameDataSO> games;
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Folder Configuration")]
    [SerializeField] private Vector2 _folderSpawnPosition = new Vector2(0, 0);

    [Header("Game Data")]
    [SerializeField] private List<DayData> _days;
    [SerializeField] private List<GameDataSO> _todayGames;

    public GameDataSO CurrentGame { get; private set; }

    private int _currentDay = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        StartDay(_currentDay);
    }

    private void StartDay(int day)
    {
        _currentDay = day;
        _todayGames = new List<GameDataSO>(_days[day].games);
        ShuffleGames(_todayGames);
        StartNextGame();
    }

    private void StartNextGame()
    {
        // Clean up the previous folder and its items
        FolderManager.Instance.ClearFolder();

        CurrentGame = GetNextGame();
        if (CurrentGame != null)
        {
            FolderManager.Instance.CreateFolder(CurrentGame, _folderSpawnPosition);
        }
        else
        {
            Debug.LogWarning("No more games for today.");
        }
    }

    public void changeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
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
            int j = Random.Range(0, i + 1);
            GameDataSO temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
    }
}
