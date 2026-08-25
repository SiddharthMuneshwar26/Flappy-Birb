using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class LogicScript : MonoBehaviour
{
    public int PlayerScore;
    public Text Scoretext;
    public GameObject GameoverScreen;
    
    [ContextMenu("increase Score")]
    public void addScore(int scoretoadd)
    {
        PlayerScore = PlayerScore + scoretoadd;
        Scoretext.text = PlayerScore.ToString();
    }

    public void RESTARTGAME(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

   public void ShowGameOverScreen()
    {
        GameoverScreen.SetActive(true);
    }

    internal void addScore()
    {
        throw new NotImplementedException();
    }
}