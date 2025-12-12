using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;

    public string PlayerName;
    public string HighScorePlayer;
    public int HighScore;

    private string savePath;
    

    private void Awake()
    {
        // Singleton
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        savePath = Application.persistentDataPath + "/savefile.json";
        LoadHighScore();
    }

    [System.Serializable]
    public class SaveData
    {
        public string HighScorePlayer;
        public int HighScore;
    }

    public void SetPlayerName(string name)
    {
        PlayerName = name;
    }

    public void SaveHighScore(int score)
    {
        HighScore = score;
        HighScorePlayer = PlayerName;

        SaveData data = new SaveData();
        data.HighScore = HighScore;
        data.HighScorePlayer = HighScorePlayer;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(savePath, json);
    }

    private void LoadHighScore()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            HighScore = data.HighScore;
            HighScorePlayer = data.HighScorePlayer;
        }
        else
        {
            HighScore = 0;
            HighScorePlayer = "None";
        }
    }
}
