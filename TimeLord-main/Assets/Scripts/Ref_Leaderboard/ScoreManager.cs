using System;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;  // Singleton instance of ScoreManager

    public TextMeshProUGUI scoreText;  // Reference to UI Text for displaying score
    public int score = 0;  // Tracks the player's score

    public int scoreMultiplier = 1;

    private void Awake()
    {
        // Ensure only one instance of ScoreManager exists
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    //public void Update()
    // {
    //if (score >= 30);
    //{
    //FMODUnity.RuntimeManager.StudioSystem.setParameterByName("Music Progression",1, true);
    // }
    //}

    private void Start()
    {
        UpdateScoreUI();
    }

    public void AddScore(int points)
    {
        points *= scoreMultiplier;
        score += points;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString();
        }
    }
    
    public int GetCurrentScore()
    {
        return score;
    }
}