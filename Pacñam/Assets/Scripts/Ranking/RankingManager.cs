using System.Collections.Generic;
using System.Linq;
using UnityEngine;


[System.Serializable]
public class GameRecordList 
{
    public List<GameRecord> records = new List<GameRecord>();
}
public class RankingManager
{
    private const string SAVE_KEY = "PACMAN_ALL_GAMES";

    //Guardar una nueva partida
    public static void SaveRecord(GameRecord record) 
    {
        List<GameRecord> records = GetAllRecords();

        records.Add(record);
        Debug.Log("REGISTROS ANTES DE GUARDAR: " + (records.Count - 1));
        Debug.Log("REGISTROS DESPUÉS DE GUARDAR: " + records.Count);
        GameRecordList data = new GameRecordList();
        data.records = records;

        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();
    }

    //obtener todas las partidas
    public static List<GameRecord> GetAllRecords() 
    {
        if(!PlayerPrefs.HasKey(SAVE_KEY))
            return new List<GameRecord>();

        string json = PlayerPrefs.GetString(SAVE_KEY);
        GameRecordList data = JsonUtility.FromJson<GameRecordList>(json);

        if(data == null || data.records == null)
            return new List<GameRecord>();

        return data.records;
    }

    //obtener las 20 mejores partidas
    public static List<GameRecord> GetTop20() 
    {
        return GetAllRecords().OrderByDescending(r => r.coins).ThenBy(r => r.movements).ThenBy(r => r.time).Take(20).ToList();
    }

    public static List<GameRecord> GetTop5()
    {
        return GetAllRecords().OrderByDescending(r => r.coins).ThenBy(r => r.movements).ThenBy(r => r.time).Take(5).ToList();
    }

    //borrar todos los datos 
    public static void ResetRanking()
    {
        PlayerPrefs.DeleteKey(SAVE_KEY);
        PlayerPrefs.Save();
    }
}
