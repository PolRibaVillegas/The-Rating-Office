using UnityEngine;

[CreateAssetMenu(fileName = "NewGame", menuName = "Censorship/Game")]
public class GameDataSO : ScriptableObject
{
    public bool isCensored;
    public string gameTitle;
    public string companyName;
    public DocumentDataSO[] documents;
    public Sprite[] photoSprites;
}
