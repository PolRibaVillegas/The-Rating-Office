using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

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
		{
			_dayApproved = false;
		}
		else
		{
			_dayApproved = true;
		}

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

    public void NextScene()
    {
	    if (_dayApproved)
	    {
		    switch (GameManager.Instance.GetCurrentDay())
		    {
			    case 1:
			    case 2:
			    case 3:
				    SceneTransitionManager.Instance.LoadScene("AscendedAnimation");
				    return;
			    case 4:
				    GameManager.Instance.ResetGame();
				    SceneTransitionManager.Instance.LoadScene("PresidentOfUSA");
				    return;
		    }
	    }

	    GameManager.Instance.ResetGame();
	    
	    if (GameManager.Instance.IsTimeFinished())
	    {
		    SceneTransitionManager.Instance.LoadScene("FiredAnimation");
		    return;
	    }

	    SceneTransitionManager.Instance.LoadScene("TraumaAnimation");
    }
    
}