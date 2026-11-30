using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene")] [SerializeField] string _firstMissionScene = "Mission1_Tutorial";
    public void StartGame()
    {
        SceneLoader.LoadScene(_firstMissionScene);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
