using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class HealthManager : MonoBehaviour
{
    public static HealthManager Instance;
    public GameObject heartPrefab;
    public Transform heartsContainer;

    public int currentLives = 5;

    private List<GameObject> hearts = new List<GameObject>(); 

    public void Awake()
    {
        Instance = this;
    }
    public void Start()
    {
        ActualizarCorazones();
    }
    public void LoseLife() 
    {
        if (currentLives <= 0) return;

        currentLives--;
        ActualizarCorazones();
        if(currentLives <= 0) 
        {
            GameStats.Instance.FinishGame();
            return;
        }

        Tablero.Instance.SituarJugador();
    }
    public void GainLife() 
    {
        currentLives++;
        ActualizarCorazones();
    }
    private void ActualizarCorazones() 
    {
        foreach (GameObject heart in hearts) { Destroy(heart); }
        hearts.Clear();
        for(int i = 0; i<currentLives; i++) 
        {
            GameObject heart = Instantiate(heartPrefab, heartsContainer);
            hearts.Add(heart);
        }
    }
}
