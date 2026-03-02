using UnityEngine;
using UnityEditor;
using System.IO;
using UnityEditor.Build.Content;

public class ImportGames
{
    [MenuItem("The Rating Office/Import games")]
    public static void ImportCSV()
    {
        string gamesPath = "Assets/ScriptableObjects/Games";
        string documentsPath = "Assets/ScriptableObjects/Documents";
        AssetDatabase.DeleteAsset(gamesPath);
        AssetDatabase.DeleteAsset(documentsPath);
        AssetDatabase.CreateFolder(Path.GetDirectoryName(gamesPath), Path.GetFileName(gamesPath));
        AssetDatabase.CreateFolder(Path.GetDirectoryName(documentsPath), Path.GetFileName(documentsPath));

        GameManager gm = Object.FindAnyObjectByType<GameManager>();
        if (gm == null)
        {
            Debug.LogError("GameManager not found in the scene.");
            return;
        }
        gm.ClearDays();

        string csvPath = Application.dataPath + "/Data/GameData.csv";

        if (!File.Exists(csvPath))
        {
            Debug.LogError("Data not found in path:" + csvPath);
            return;
        }

        string[] lines;
        try
        {
            using (FileStream fs = new FileStream(csvPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (StreamReader reader = new StreamReader(fs))
            {
                lines = reader.ReadToEnd().Split(new[] { "\r\n", "\r", "\n" }, System.StringSplitOptions.None);
            }
        }
        catch (IOException ex)
        {
            Debug.LogError($"Failed to read CSV file. Please close the file if it's open in another application. Error: {ex.Message}");
            return;
        }

        for (int i = 1; i < lines.Length; i++)
        {
            string[] data = lines[i].Split(';');

            if (data.Length < 7 || data[2] == " ")
            {
                Debug.LogWarning($"Line {i + 1} does not have enough columns. Skipping.");
                continue;
            }

            GameDataSO game = ScriptableObject.CreateInstance<GameDataSO>();

            game.isCensored = data[1] == "1";
            game.gameTitle = data[3];
            game.companyName = data[4];

            int n = int.Parse(data[7]);
            
            game.photoSprites = new Sprite[n];
            
            for (int j = 0; j < n; j++)
            {
                game.photoSprites[j] = LoadSprite(data[2] + "_0" + (j + 1));
            }
            
            game.documents = new DocumentDataSO[2];
            
            if (data[5] != "")
            {
                DocumentDataSO description = ScriptableObject.CreateInstance<DocumentDataSO>();
                description.title = game.gameTitle + " Description";
                description.pages = DivideContentIntoPages(data[5]);
                game.documents[0] = description;
                AssetDatabase.CreateAsset(description, documentsPath + "/" + data[2] + "_Description.asset");
            }

            if (data[6] != "")
            {
                DocumentDataSO history = ScriptableObject.CreateInstance<DocumentDataSO>();
                history.title = game.gameTitle + " History";
                history.pages = DivideContentIntoPages(data[6]);
                game.documents[1] = history;
                AssetDatabase.CreateAsset(history, documentsPath + "/" + data[2] + "_History.asset");
            }
            AssetDatabase.CreateAsset(game, gamesPath + "/" + data[2] + ".asset");
            gm.AddGame(int.Parse(data[0]), game);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static Sprite LoadSprite(string spriteName)
    {
        string path = "Assets/Sprites/Games/" + spriteName + ".png";
        
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    
    private static string[] DivideContentIntoPages(string content)
    {
        int charactersFirstPage = 908;
        int charactersOtherPages = 1219;
        
        if (string.IsNullOrEmpty(content))
            return new [] { "" };
    
        int pageCount = 1;
        int remainingContent = content.Length - charactersFirstPage;
        if (remainingContent > 0)
        {
            pageCount += Mathf.CeilToInt((float)remainingContent / charactersOtherPages);
        }
        
        string[] pages = new string[pageCount];
        int currentIndex = 0;
    
        for (int i = 0; i < pageCount; i++)
        {
            int charactersForThisPage = (i == 0) ? charactersFirstPage : charactersOtherPages;
            int length = Mathf.Min(charactersForThisPage, content.Length - currentIndex);
            string pageContent = content.Substring(currentIndex, length);
            pages[i] = pageContent;
            currentIndex += length;
        }
    
        return pages;
    }
    
}