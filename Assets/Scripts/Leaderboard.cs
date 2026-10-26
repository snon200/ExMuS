using UnityEngine;
using UnityEngine.UI;
using Dan.Main;
using System;

public class Leaderboard : MonoBehaviour
{
    [HideInInspector] public int lastScore = 0;

    private Text myLeaderboard;
    private int minScore = 0;

    private void Start()
    {
        LeaderboardCreator.ResetPlayer();
    }

    public void LoadEntries(Text leaderboardText)
    {
        myLeaderboard = leaderboardText;
        string newLeaderboardText = "";

        Leaderboards.ExmusLeaderboard.GetEntries(entries =>
        {
            try
            {
                for (int i = 0; i < 5; i++)
                {
                    string newEntry = $"{entries[i].Rank}. {entries[i].Username} - {entries[i].Score} \n";
                    //Debug.Log(newEntry);

                    newLeaderboardText += newEntry;

                    //update lowest score
                    if (minScore == 0 || minScore > entries[i].Score)
                        minScore = entries[i].Score;
                }

                Debug.Log(newLeaderboardText);
                leaderboardText.text = newLeaderboardText;
            }
            catch (Exception ex)
            {
                Debug.Log(ex.ToString());
                leaderboardText.text = "Error loading leaderboard";
            }
        });
    }

    public void UploadEntry(string username, int score)
    {
        lastScore = score;
        Debug.Log("upload new score if " + score.ToString() + " > " + minScore.ToString());
        //if new score is in top 5 upload it to database
        if (score > minScore)
        {
            Leaderboards.ExmusLeaderboard.UploadNewEntry(username, score, isSuccessful =>
            {
                if (isSuccessful)
                {
                    LoadEntries(myLeaderboard);
                    Debug.Log("new score added: " + username + " - " + score.ToString());
                }
            });
        }
    }
}
