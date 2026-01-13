using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LoadAndReload : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("Demo_Scene"); 
        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1f;
    }

    public void ExitGame()
    {
        #if UNITY_EDITOR           // compile time
            UnityEditor.EditorApplication.isPlaying = false; 
        #else
            Application.Quit();
        #endif
    }

    public void Home()
    {
        SceneManager.LoadScene("Home_Scene"); 
    }
}
