using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreenController : MonoBehaviour
{
    [Header("Background")]
    [SerializeField] Image _backgroundImage;
    [SerializeField] Sprite[] _backgrounds;

    [Header("Progress")]
    [SerializeField] Slider _progressBar;

    [Header("Settings")]
    [SerializeField, Min(0f)] float _minimumDisplayTime = 0.5f;

    private IEnumerator Start()
    {
        SetRandomBackground();
        if (_progressBar != null) _progressBar.value = 0f;
        yield return null;

        string targetScene = LoadingScreenLoader.TargetSceneName;

        if (string.IsNullOrWhiteSpace(targetScene))
        {
            Debug.LogError("LoadingScreen: Target scene not found!");
            yield break;
        }

        AsyncOperation operation = SceneManager.LoadSceneAsync(targetScene);
        if (operation == null)
        {
            Debug.LogError($"Cannot load scene: {targetScene}");
            yield break;
        }
        operation.allowSceneActivation = false;

        float elapsedTime = 0f;

        while (operation.progress < 0.9f || elapsedTime < _minimumDisplayTime)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                operation.progress / 0.9f
            );

            if (_progressBar != null)
                _progressBar.value = progress;

            yield return null;
        }
        if (_progressBar != null) _progressBar.value = 1f;
        operation.allowSceneActivation = true;
    }

    private void SetRandomBackground()
    {
        if (_backgroundImage == null) return;
        if (_backgrounds == null || _backgrounds.Length == 0) return;

        int randomIndex = Random.Range(0, _backgrounds.Length);
        _backgroundImage.sprite = _backgrounds[randomIndex];
    }

}
