using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int currentDay;
    [SerializeField] private GameDataSO[][] games;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            currentDay = 0;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        //if (current scene == core gameplay) --> agafar 1r random joc
    }

    public void changeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void configureRandomGame()
    {
        
    }

    public void OpenFolder(GameDataSO data)
    {
        TableManager.Instance.SpawnGameObjects(data);
    }
}
