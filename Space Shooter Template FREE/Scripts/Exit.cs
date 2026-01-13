using UnityEngine;  

public class Exit : MonoBehaviour {

    public void ExitGame()
    {
        #if UNITY_EDITOR           // compile time
            UnityEditor.EditorApplication.isPlaying = false; 
        #else
            Application.Quit();
        #endif
    }
}