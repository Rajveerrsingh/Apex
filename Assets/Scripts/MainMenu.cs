using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Level 1";

    public void StartGame()
    {   
        ScoreManager.Reset();
        RunUpgrades.Reset();
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }
} 

