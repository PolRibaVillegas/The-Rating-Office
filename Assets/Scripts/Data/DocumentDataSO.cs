using UnityEngine;

[CreateAssetMenu(fileName = "NewDocument", menuName = "Censorship/Document")]
public class DocumentDataSO : ScriptableObject
{
    public string decription;
    public int position;
    public string documentTitle;
    public string companyName;
    public string[] pages;
}
