using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// This script defines which sprite the 'Player" uses and its health.
/// </summary>

public class Player : MonoBehaviour
{
    public TMP_Text killText;

    public GameObject destructionFX;

    public static Player instance; 

    public Image[] hearts;

    public GameObject UI;

    public GameObject gameOverUI;

    private int killCount = 0;

    private int player_health = 3;

    private void Awake()
    {
        if (instance == null) 
            instance = this;
    }

    private void TakeDamage(int player_health)
    {
        hearts[player_health].enabled = false;
    }


    //method for damage proceccing by 'Player'
    public void GetDamage(int damage)   
    {
        player_health --;
        TakeDamage(player_health);
        if(player_health == 0)
        {
            Destruction();
            Time.timeScale = 0f;
            UI.SetActive(false);
            gameOverUI.SetActive(true);
        }
    }    

    public void AddKill()
    {
        killCount++;
        killText.text = killCount.ToString();
    }

    //'Player's' destruction procedure
    void Destruction()
    {
        PlayerPrefs.SetInt("KillCount", killCount);
        if(PlayerPrefs.GetInt("HighKillCount", 0) < killCount)
            PlayerPrefs.SetInt("HighKillCount", killCount);
        PlayerPrefs.Save(); 
        Instantiate(destructionFX, transform.position, Quaternion.identity); //generating destruction visual effect and destroying the 'Player' object
        Destroy(gameObject);
    }

}
















