using UnityEngine;

[CreateAssetMenu(fileName = "NewDocument", menuName = "Censorship/Document")]
public class DocumentDataSO : ScriptableObject
{
    public string title;
    public string[] pages;
}