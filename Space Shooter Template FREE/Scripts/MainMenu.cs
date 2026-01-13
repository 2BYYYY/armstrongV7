using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public TMP_Text highScore;

    public TMP_Text recentScore;
    void Start()
    {
        highScore.text = PlayerPrefs.GetInt("HighKillCount", 0).ToString();
        recentScore.text = PlayerPrefs.GetInt("KillCount", 0).ToString();
        
    }
}
