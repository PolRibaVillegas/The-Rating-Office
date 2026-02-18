using UnityEngine;
using UnityEditor;
using System.IO;
using UnityEditor.Build.Content;

public class ImportGames
{
    [MenuItem("The Rating Office/Import games")]
    public static void ImportCSV()
    {
        string folderPath = "Assets/ScriptableObjects/Games";
        AssetDatabase.DeleteAsset(folderPath);
        AssetDatabase.CreateFolder(Path.GetDirectoryName(folderPath), Path.GetFileName(folderPath));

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

        string[] lines = File.ReadAllLines(csvPath);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] data = lines[i].Split(',');

            GameDataSO game = ScriptableObject.CreateInstance<GameDataSO>();

            game.gameTitle = data[2];
            game.companyName = data[3];
            game.description = data[4];
            //game.hasViolence = bool.Parse(data[4]);
            game.photoSprites = new Sprite[3] {
                LoadSprite(data[1] + "_01"),
                LoadSprite(data[1] + "_02"),
                LoadSprite(data[1] + "_03")
            };

            string fileName = data[1] + ".asset";
            string path = "Assets/ScriptableObjects/Games/" + fileName;

            AssetDatabase.CreateAsset(game, path);
            
            gm.AddGame(int.Parse(data[0]), game);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static Sprite LoadSprite(string spriteName)
    {
        string path = "Assets/Sprites/Games/" + spriteName + ".jpg";
        
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}