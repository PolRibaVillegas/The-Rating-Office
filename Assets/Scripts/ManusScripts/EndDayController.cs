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
    }
}