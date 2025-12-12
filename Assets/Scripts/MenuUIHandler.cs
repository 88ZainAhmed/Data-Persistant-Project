using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class StartMenu : MonoBehaviour
{
    public TMP_InputField nameInput;
    public TextMeshProUGUI highScoreText;

    private void Start()
    {
        highScoreText.text = $"High Score: {DataManager.Instance.HighScore} by {DataManager.Instance.HighScorePlayer}";
    }
    public void OnStartButton()
    {
        string playerName = nameInput.text;
        if (!string.IsNullOrEmpty(playerName))
        {
            DataManager.Instance.SetPlayerName(playerName);
            SceneManager.LoadScene(1);
        }
    }
}

