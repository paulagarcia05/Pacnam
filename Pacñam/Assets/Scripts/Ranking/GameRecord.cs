using System;
using UnityEngine;


[Serializable]
public class GameRecord
{
    public string initials;
    public int coins;
    public int movements;
    public float time;
    public string date;

    public GameRecord(string initials, int coins, int movements, float time)
    {
        this.initials = initials;
        this.coins = coins;
        this.movements = movements;
        this.time = time;
        date = DateTime.Now.ToString("yyyy_MM-dd HH:mm:ss");
    }
}
