using UnityEngine;

[CreateAssetMenu(fileName = "NewGame", menuName = "Censorship/Game")]
public class GameDataSO : ScriptableObject
{
    public bool isCensored;
    public string gameTitle;
    public string companyName;
    public string history;
    public string description;
    public Sprite[] photoSprites;
}
