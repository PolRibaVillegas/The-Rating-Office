using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager singleton;

    private int currentDay;
    private Game currentGame;

    void Awake()
    {
        if (singleton == null)
        {
            singleton = this;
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

    public void configureRandomGame(Game game)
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

    public void createInteractableGameObject(Game game)
    {
        //TODO - Pol
    }
}
