using UnityEngine;

[CreateAssetMenu(fileName = "NewDocument", menuName = "Censorship/Document")]
public class DocumentDataSO : ScriptableObject
{
    public string gameTitle;
    public string companyName;
    public string description;
    public string[] pages;
    public int position;
}
