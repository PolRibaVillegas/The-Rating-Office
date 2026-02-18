using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int currentDay;
    private GameDataSO currentGame;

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

        //if (current scene == core gameplay) --> agafar 1r random joc
    }

    public void changeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void configureRandomGame(GameDataSO game)
    {
        //TODO - Nil
        //tingues en compte que per agafar un  joc el pots demanar de la "base de dades" -> GamesDB
        //amb el metode per dia getRandomGame(currentDay);
        //el metode retorna la direcció del directori que conte el fitxer de la documentació la portada i les fotografies (en tehoria 2 fotos/joc)
        //agafar i afegir les variables al objecte game utilitzant els metodes de la clase Game

        //has de decidir com vols que estiguin estructurats els fixtes de la documentació
        //i també com es guardará a la variable string de la clase Document pq després jo pugui implementar la lectura del string
        //i mostrar-ho per pantalla amb els salts de línea
    }

    public void OpenFolder(GameDataSO data)
    {
        TableManager.Instance.SpawnGameObjects(data);
    }
}
