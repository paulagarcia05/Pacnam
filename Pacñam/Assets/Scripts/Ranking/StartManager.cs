using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class StartManager : MonoBehaviour
{
    public TMP_Text rankingText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MostrarRanking();
    }
    void MostrarRanking()
    {
        List<GameRecord> ranking = RankingManager.GetTop5();

        rankingText.text = "RANKING\n\n";

        for (int i = 0; i < ranking.Count; i++)
        {
            GameRecord record = ranking[i];

            rankingText.text +=
                (i + 1) + ". " +
                record.initials + " | " +
                record.coins + " monedas | " +
                record.movements + " mov. | " +
                record.time.ToString("F1") + " s\n";
        }
    }
   
}
