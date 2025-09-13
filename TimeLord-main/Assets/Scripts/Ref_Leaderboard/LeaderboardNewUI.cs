using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public struct LeaderboardEntry
{
    public string Name;
    public int Score;
    public int Time;
} 

public class LeaderboardNewUI : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private TimerSystem timer;
    [SerializeField] private GameObject nameInputPanel;
    [SerializeField] private GameObject leaderboardPanel;

    [SerializeField] private Transform leaderboardContainer;
    [SerializeField] private GameObject leaderboardEntryPrefab;
    [SerializeField] private TMP_InputField textInput;

    private List<LeaderboardEntry> _leaderboardData = new List<LeaderboardEntry>();

    // Start is called before the first frame update
    void Start()
    {
        nameInputPanel.SetActive(false);
        
        if(leaderboardPanel.activeSelf) OpenLeaderboard();
    }

    public void OpenNameEntry()
    {
        nameInputPanel.SetActive(true);
        leaderboardPanel.SetActive(false);
    }

    public void OpenLeaderboard()
    {
        nameInputPanel.SetActive(false);
        leaderboardPanel.SetActive(true);

        PopulateScoreContainer();
    }

    private void SortScore()
    {
        _leaderboardData = _leaderboardData.OrderByDescending(entry => entry.Score - entry.Time).ToList();
    }

    private void PopulateScoreContainer()
    {
        LoadScore();
        SortScore();
        foreach (var entry in _leaderboardData)
        {
            var lePrefab = Instantiate(leaderboardEntryPrefab, Vector3.zero, Quaternion.identity, leaderboardContainer);
            lePrefab.transform.GetChild(0).GetComponent<TMP_Text>().text = entry.Name;
            lePrefab.transform.GetChild(1).GetComponent<TMP_Text>().text = entry.Score.ToString();
            //lePrefab.transform.GetChild(2).GetComponent<TMP_Text>().text = timer.FormatTime(entry.Time);
        }
    }

    public void LoadScore()
    {
        _leaderboardData.Clear();
        for (var i = 0; i < 999999; i++)
        {
            var entryName = PlayerPrefs.GetString("LeaderboardName_" + i);
            var entryScore = PlayerPrefs.GetInt("LeaderboardScore_" + i);
            var entryTime = PlayerPrefs.GetInt("LeaderboardTime_" + i);

            if (string.IsNullOrEmpty(entryName)) break;

            _leaderboardData.Add(new LeaderboardEntry() { Name = entryName, Score = entryScore, Time = entryTime  });
        }
    }

    public void SaveScore()
    {
        var nameString = textInput.text;
        if (string.IsNullOrEmpty(nameString)) return;

        LoadScore();
        var num = _leaderboardData.Count;

        PlayerPrefs.SetString("LeaderboardName_" + num, nameString);
        PlayerPrefs.SetInt("LeaderboardScore_" + num, scoreManager.score);
        //PlayerPrefs.SetInt("LeaderboardTime_" + num, (int)timer.timeRemaining);
        
        Debug.Log("timer has been set");
    }
}