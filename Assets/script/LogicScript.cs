using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public TextMeshProUGUI scoreText;
    public int scoreToAdd = 1;

    [ContextMenu("Increase Score")]
    public void addScore()
    {
        playerScore += scoreToAdd;
        Debug.Log("current score: " + playerScore); 
        scoreText.text = playerScore.ToString();
    }
    
    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
