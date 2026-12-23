using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStats : MonoBehaviour
{
    public static GameStats Instance;

    public int coins = 0;
    public int movements = 0;

    private float startTime;
    private float endTime;

    private bool partidaFinalizada = false;

    private int nextExtraLife = 100;

    public float GetTime() 
    {
        if (partidaFinalizada) return endTime;
        return Time.time - startTime;
    }
    private void Awake()
    {
        if(Instance != null && Instance != this) 
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    public void StartGame() 
    {
        coins = 0;
        movements = 0;
        startTime = Time.time;
        endTime = 0;
        partidaFinalizada=false;
    }
    public void AddCoin() 
    {
        coins++;
        if (coins >= nextExtraLife) 
        {
            HealthManager.Instance.GainLife();
            nextExtraLife += 100;
        }
    }
    public void AddMovement() {movements++;}
    public void FinishGame() 
    {
        if(partidaFinalizada) return;
        partidaFinalizada = true;
        endTime = Time.time - startTime;
        SceneManager.LoadScene("Finish");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
