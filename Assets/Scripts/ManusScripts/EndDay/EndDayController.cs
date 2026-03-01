using System;
using TMPro;
using UnityEngine;

public class EndDayController : MonoBehaviour
{
	public static EndDayController Instance { get; private set; }

	private bool _dayApproved  = false;
	private int _totalGames = 0;
	private int _gamesWellRated = 0;
	
	[SerializeField] private TextMeshProUGUI _dayNumText;
	[SerializeField] private TextMeshProUGUI _totalGamesText;
	[SerializeField] private TextMeshProUGUI _gamesWellRatedText;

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

    private void Destroy(object gameObject)
    {
        throw new NotImplementedException();
    }

    private void Start()
    {
		foreach (bool gameRated in GameManager.Instance.GetGamesWellRated()){
			if (gameRated) _gamesWellRated++;
			_totalGames++;
		}

		if (_gamesWellRated < _totalGames || GameManager.Instance.IsTimeFinished())
			_dayApproved = false;
		else
			_dayApproved = true;
		
		_dayNumText.text = GameManager.Instance.GetCurrentDay().ToString();
		_totalGamesText.text = _totalGames.ToString();
		_gamesWellRatedText.text = _gamesWellRated.ToString();
    }
    
    private void OnEnable()
    {
        GameEvents.OnNextScene += NextScene;
    }

    private void OnDisable()
    {
        GameEvents.OnNextScene -= NextScene;
    }

    //TODO : metode que si apretas un boto es cridi a partir d'un evento.
    public void NextScene()
    {
	    //DEBUG
	    Debug.Log("Hola caracola next scene!");
	    
	    if (_dayApproved)
	    {
		    switch (GameManager.Instance.GetCurrentDay())
		    {
			    case 1:
				    //TODO show animation of the employee ascend to employee of the company
				    break;
			    case 2:
				    //TODO show animation of the employee ascend to manager of the company
				    break;
			    case 3:
				    //TODO show animation of the employee ascend to CEO of the company
				    break;
			    case 4:
				    //TODO show final animation of the employee ascend to President of The USA
				    break;
			    default:
				    Debug.Log("No more days to start!"); //This is error case, should never happen, but if it does player losses the game
				    break;
		    }
	    }

	    if (GameManager.Instance.IsTimeFinished())
	    {
		    //TODO show animation of the employee getting fired and then load the game over scene
	    }

	    //TODO show animation of one random guy getting traumatised by the bad games and then load the fire animation and then load the game over scene
    }
    
}