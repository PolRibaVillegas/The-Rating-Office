using UnityEngine;
using UnityEngine.Rendering;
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

    [SerializeField] private List<DayData> _days;
    [SerializeField] private List<GameDataSO> _todayGames;
    public GameDataSO CurrentGame { get; private set; }
    private int currentDay;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            currentDay = 0;
            _todayGames = new List<GameDataSO>(_days[currentDay].games);
            ShuffleGames(_todayGames);
            CurrentGame = GetNextGame();
        }
        else
        {
            Destroy(gameObject);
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

    public GameDataSO GetNextGame()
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

    private void CreateFolder()
    {
        TableManager.Instance.CreateFolder();
    }
}

