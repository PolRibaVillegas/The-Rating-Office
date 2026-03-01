using System;
using TMPro;
using UnityEngine;

public class EndDayController : MonoBehaviour
{
	public static EndDayController Instance { get; private set; }

	private bool _dayApproved  = false;
	private int _totalGames = 0;
	private int _gamesWellRated = 0;
	
	[SerializeField] private TextMeshProUGUI _dayAprovedText;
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

		if (_gamesWellRated < _totalGames)
			_dayApproved = false;
		else
			_dayApproved = true;
		
		Debug.Log("The total number of games you ratted today is: " + _totalGames);
		Debug.Log("The number of games you ratted well  today is:" + _gamesWellRated);
		Debug.Log("The number of games you ratted bad  today is:" + (_totalGames - _gamesWellRated));
		
		if (_dayApproved)
			Debug.Log("Congratulations! You have approved the day!");
		else
		{
			Debug.Log("Congratulations! You have not approved the day!");
		}
    }
}