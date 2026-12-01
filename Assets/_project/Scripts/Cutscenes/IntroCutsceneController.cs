using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Build.Content;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class IntroCutsceneController : MonoBehaviour
{
    [Header("Video")]
    [SerializeField] VideoPlayer _videoPlayer;
    [SerializeField] AudioSource _audioSource;

    [Header("UI")]
    [SerializeField] GameObject _preparePanel;
    [SerializeField] TMP_Text _prepareText;
    [SerializeField] Button _skipButton;
    [Header("Next Scene")][SerializeField] string _nextScene = "Mission1_Tutorial";

    bool _isleaving;
    AsyncOperation _sceneLoadOperation;

    private void Awake()
    {
        if (_videoPlayer == null)
        {
            enabled = false;
            return;
        }
        Time.timeScale = 1f;
        _videoPlayer.playOnAwake = false;
        _videoPlayer.isLooping = false;
        _videoPlayer.waitForFirstFrame = true;

        _videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
        if(_audioSource != null)
        {
            _audioSource.playOnAwake = false;
            _audioSource.loop = false;
            _audioSource.spatialBlend = 0f;

            _videoPlayer.SetTargetAudioSource(0, _audioSource);
        }
        else
        {
            Debug.LogWarning("Cutscene AudioSource is missing!");
        }
        _videoPlayer.prepareCompleted += OnVideoPrepared;
        _videoPlayer.loopPointReached += OnVideoFinished;
        _videoPlayer.errorReceived += OnVideoError;

        if (_skipButton != null)
        {
            _skipButton.onClick.AddListener(SkipCutscene);
        }
    }
    private void Start()
    {
        if (_preparePanel != null) _preparePanel.SetActive(true);
        if (_videoPlayer.clip == null)
        {
            if (_videoPlayer.clip == null)
            {
                return;
            }
        }
        //preload next scene
        StartCoroutine(PreloadNextScene());
        _videoPlayer.Prepare();
    }
    IEnumerator PreloadNextScene()
    {
        _sceneLoadOperation = SceneManager.LoadSceneAsync(_nextScene,LoadSceneMode.Single);

        if (_sceneLoadOperation == null)
        {
            yield break;
        }

        //not change scene yet
        _sceneLoadOperation.allowSceneActivation = false;
        while (_sceneLoadOperation.progress < 0.9f)
        {
            yield return null;
        }

        Debug.Log("Mission1 is ready!");
    }
    void OnVideoPrepared(VideoPlayer videoPlayer)
    {
        if (_isleaving) return;
        if (_preparePanel != null) _preparePanel.SetActive(false);

        videoPlayer.Play();
    }
    void OnVideoFinished(VideoPlayer videoPlayer)
    {
        GoToNextScene();
    }
    void OnVideoError(VideoPlayer videoPlayer, string error)
    {
        ShowVideoError(error);
    }
    void ShowVideoError(string error)
    {
        if (_preparePanel != null) _preparePanel.SetActive(true);
        if (_prepareText != null) _prepareText.text = "Unable to load cinematic.\nPress SKIP to continue.";
    }
    void SkipCutscene()
    {
        GoToNextScene();
    }
    void GoToNextScene()
    {
        if (_isleaving) return;
        _isleaving = true;
        if (_videoPlayer != null) _videoPlayer.Stop();
        StartCoroutine(ActivateNextScene());
    }
    //in case skip
    IEnumerator ActivateNextScene()
    {
        while (_sceneLoadOperation == null || _sceneLoadOperation.progress < 0.9f)
        {
            yield return null;
        }
        Debug.Log("Activating Mission1...");
        _sceneLoadOperation.allowSceneActivation = true;
    }
    private void OnDestroy()
    {
        if (_videoPlayer != null)
        {
            _videoPlayer.prepareCompleted -= OnVideoPrepared;
            _videoPlayer.loopPointReached -= OnVideoFinished;
            _videoPlayer.errorReceived -= OnVideoError;
        }

        if (_skipButton != null)
        {
            _skipButton.onClick.RemoveListener(SkipCutscene);
        }
    }
}
