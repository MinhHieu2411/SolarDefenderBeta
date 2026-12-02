using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] string _firstScene = "IntroCutscene";
    [SerializeField] string _tutorialScene = "Tutorial_Scene";
    [SerializeField] string _survivalScene = "Survival_Scene";
    public void StartGame()
    {
        LoadingScreenLoader.Load(_firstScene);
    }
    public void StartTutorial()
    {
        LoadingScreenLoader.Load(_tutorialScene);
    }
    public void StartSurvival()
    {
        LoadingScreenLoader.Load(_survivalScene);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
