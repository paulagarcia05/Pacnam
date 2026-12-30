using NUnit.Framework;
using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class FinishManager : MonoBehaviour
{
    public TMP_InputField initialsInput;
    public TMP_Text rankingText;
    public TMP_Text statsText;

    private bool saved = false;

    private StatisticsAnalyzer statisticsAnalyzer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        statisticsAnalyzer = GameObject.Find("StatisticsAnalyzer").GetComponent<StatisticsAnalyzer>(); ;
        MostrarEstadisticas();
        MostrarRanking();
    }

    void MostrarEstadisticas() 
    {
        statsText.text = 
            "MONEDAS: " + GameStats.Instance.coins +
            "\nMOVIMIENTOS: " + GameStats.Instance.movements +
            "\nTIEMPO: " + GameStats.Instance.GetTime().ToString("F1") + " s";
    }
    public void GuardarPartida() 
    {
        Debug.Log("GuardarPartida() se ha ejecutado");
        if (saved) return;
        string initials = initialsInput.text.Trim().ToUpper();

        if (initials.Length < 1) 
        {
            Debug.LogWarning("Introduce tus iniciales");
            return;
        }
        if(initials.Length > 3)
            initials = initials.Substring(0, 3);

        GameRecord record = new GameRecord(initials, GameStats.Instance.coins, GameStats.Instance.movements, GameStats.Instance.GetTime());

        RankingManager.SaveRecord(record);

        saved = true;

        initialsInput.interactable = false;
        MostrarRanking();
        statisticsAnalyzer.MostrarEstadisticas();
    }

    void MostrarRanking() 
    {
        List<GameRecord> ranking = RankingManager.GetTop20();
        rankingText.text = "";
        for (int i = 0; i<ranking.Count; i++) 
        {
            GameRecord record = ranking[i];

            rankingText.text += 
                (i+1) + ". " +
                record.initials + " | " + 
                record.coins + " monedas | " +
                record.movements + " mov. | " + 
                record.time.ToString("F1") + " s\n";
        }
    }
    public void ResetDatos() 
    {
        RankingManager.ResetRanking();
        MostrarRanking();
    }
}
