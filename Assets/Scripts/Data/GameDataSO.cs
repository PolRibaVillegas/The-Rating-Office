using UnityEngine;

[System.Flags]
public enum GameFlags { None = 0, Violence = 1, Nudity = 2, Political = 3 }

[CreateAssetMenu(fileName = "NewGame", menuName = "Censorship/Game")]
public class GameDataSO : ScriptableObject
{
    public string gameTitle;
    public string companyName;
    public GameFlags contentFlags;
    public DocumentDataSO documentData;
    public Sprite[] photoSprites;
}
