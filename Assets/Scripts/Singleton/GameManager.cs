using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public enum GameMode
    {
        Tutorial,
        None,
        Simulation,
        Test
    }

    public GameMode gameMode;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void TutorialScene(){
        LoadingSystem.Instance.LoadScene(0);
    }

    public void ToMainMenu(){
        LoadingSystem.Instance.LoadScene(1);
    }
    
    public void SimulationStage(){
        LoadingSystem.Instance.LoadScene(2);
    }

    public void TestStage(){
        LoadingSystem.Instance.LoadScene(3);
    }
        
    public void QuitGame(){
        PlayerLogged.loggedUsername = null;
        Application.Quit();
    }


}
