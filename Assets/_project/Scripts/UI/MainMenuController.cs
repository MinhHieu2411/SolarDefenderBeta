using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] string _firstMissionScene = "Mission1_Tutorial";
    [SerializeField] string _tutorialScene = "Tutorial_Scene";
    [SerializeField] string _survivalScene = "Survival_Scene";
    public void StartGame()
    {
        SceneLoader.LoadScene(_firstMissionScene);
    }
    public void StartTutorial()
    {
        SceneLoader.LoadScene(_tutorialScene);
    }
    public void StartSurvival()
    {
        SceneLoader.LoadScene(_survivalScene);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
