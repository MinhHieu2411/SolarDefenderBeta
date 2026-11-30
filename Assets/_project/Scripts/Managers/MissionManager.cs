using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance { get; set; }

    [Header("Mission Setup")]
    [SerializeField] MissionData _missionData;
    [SerializeField] MissionUI _missionUI;
    [Header("Settings")]
    [SerializeField] bool _pauseWhileBrief = true;
    [SerializeField] float _objectiveTransitionDelay = 10f;
    [SerializeField] EnemyShipManager _enemyShipManager;

    bool _transitioningObjective;

    int _objectiveIndex;
    int _objectiveProgress;
    bool _openBrief;
    bool _missionEnded;
    public bool IsGameplayInputBlocked => _openBrief || _missionEnded;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    private void Start()
    {
        if(_missionData == null || _missionUI == null)
        {
            enabled = false;
            return;
        }
        Time.timeScale = 1f;
        _missionUI.Init();
        if(_missionData._objectives == null || _missionData._objectives.Length == 0)
        {
            enabled = false;
            return;
        }
        ActivateCurrentObjective();
    }

     void ActivateCurrentObjective()
    {
        if(_objectiveIndex >= _missionData._objectives.Length)
        {
            CompleteMission();
            return;
        }
        MissionObjective objective = _missionData._objectives[_objectiveIndex];
        _objectiveProgress = 0;
        _openBrief = true;

        _missionUI.UpdateTracker(objective, _objectiveProgress);
        _missionUI.ShowBrief(objective, _objectiveIndex + 1, _missionData._objectives.Length);
        if (_pauseWhileBrief)
        {
            Time.timeScale = 0f;
        }
        GameManager.Instance?.SetUIInputMode(true);
    }
    public void CloseCurrentBrief()
    {
        if (_missionEnded || !_openBrief) return;
        _openBrief = false;
        _missionUI.CloseBrief();
        if (_pauseWhileBrief) Time.timeScale = 1f;

        GameManager.Instance?.SetUIInputMode(false);
    }
    public void ReportProgress(string objectiveID, int amount = 1)
    {
        if (_missionEnded || _openBrief || _transitioningObjective || amount <= 0) return;
        if (_objectiveIndex >= _missionData._objectives.Length) return;

        MissionObjective objective = _missionData._objectives[_objectiveIndex];

        if (objective.objectiveID != objectiveID) return;

        _objectiveProgress = Mathf.Min(_objectiveProgress + amount, objective.requiredAmount);
        _missionUI.UpdateTracker(objective, _objectiveProgress);

        if (_objectiveProgress >= objective.requiredAmount) CompleteCurrentObjective();
    }

    public void CompleteCurrentObjective()
    {
        if (_transitioningObjective || _missionEnded) return;
        //stop spawn
        if(_objectiveIndex == _missionData._objectives.Length) MissionManager.Instance?.ReportProgress("tutorial_destroy");
        _transitioningObjective = true;
        StartCoroutine(TransitionToNextObjective());
    }
    private IEnumerator TransitionToNextObjective()
    {
        yield return new WaitForSeconds(_objectiveTransitionDelay);
        _objectiveIndex++;
        _transitioningObjective = false;
        ActivateCurrentObjective();
    }

    public void CompleteMission()
    {
        if (_missionEnded) return;
        _missionEnded = true;
        _openBrief = false;
        Time.timeScale = 0f;
        _missionUI.ShowCompleted();
        GameManager.Instance?.SetUIInputMode(true);
    }
    public void FailedMission(string reason)
    {
        if (_missionEnded) return;
        _missionEnded = true;
        _openBrief = false;

        Time.timeScale = 0f;
        _missionUI.ShowFailed(reason);
        GameManager.Instance?.SetUIInputMode(true);
    }
    public void RetryMission()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene( SceneManager.GetActiveScene().name);
    }
    public void NextMission()
    {
        SceneLoader.LoadScene("Mission2_Scramble");
    }
    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneLoader.LoadScene("MainMenu");
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Time.timeScale = 1f;
        }
    }
}
