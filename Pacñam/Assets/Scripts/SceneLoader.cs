using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
 
    public void EscenaPrincipal()
    {
        GameStats.Instance.StartGame();
        SceneManager.LoadScene("SampleScene");
    }
    public void FinishScene() 
    {
        SceneManager.LoadScene("Finish");
    }
    public void StartScene()
    {
        SceneManager.LoadScene("Start");
    }
    public void ExitGame() 
    {
        Application.Quit();
    }

}
