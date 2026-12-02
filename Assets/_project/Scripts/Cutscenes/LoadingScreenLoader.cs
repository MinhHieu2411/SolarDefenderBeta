using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreenLoader : MonoBehaviour
{
    private const string LoadingSceneName = "LoadingScreen";
    public static string TargetSceneName { get; private set; }
    public static void Load(string targetSceneName)
    {
        if (string.IsNullOrWhiteSpace(targetSceneName))
        {
            Debug.LogError("Target scene name is empty!");
            return;
        }

        TargetSceneName = targetSceneName;
        SceneManager.LoadScene(LoadingSceneName);
    }
}
