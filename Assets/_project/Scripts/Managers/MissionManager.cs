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
    [SerializeField] string _nextMission = "Mission2_Scramble";

    [Header("Mothership Integration")]
    [SerializeField] MothershipController _mothership;
    [SerializeField] Transform _mothershipDestination;
    [SerializeField] string _mothershipMoveObjectiveID;
    [SerializeField] string _mothershipSupportObjectiveID;
    [SerializeField] string _mothershipBossCombatObjectiveID;
    [SerializeField] Transform _mothershipBossTarget;
    MothershipMovementControls _mothershipMovement;

    [Header("Mission Introduction")]
    [SerializeField] AudioSource _introAudioSource;
    [SerializeField, Min(0f)] float _missionStartDelay = 10f;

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
        _openBrief = false;
        GameManager.Instance?.SetUIInputMode(false);
        StartCoroutine(MissionOpening());
    }
    private void OnEnable()
    {
        if (_mothership == null) return;

        _mothershipMovement = _mothership.MovementController;
        if (_mothershipMovement == null) return;
        _mothershipMovement.DestinationReached.AddListener(OnMothershipDestinationReached);
        _mothershipMovement.DestinationReached.AddListener(OnMothershipDestinationReached);
    }

    private void OnDisable()
    {
        if (_mothershipMovement != null)
        {
            _mothershipMovement.DestinationReached.RemoveListener(OnMothershipDestinationReached);
        }
    }

    void OnMothershipDestinationReached()
    {
        if (string.IsNullOrEmpty(_mothershipMoveObjectiveID)) return;
        ReportProgress(_mothershipMoveObjectiveID);
    }
    private IEnumerator MissionOpening()
    {
        float startTime = Time.realtimeSinceStartup;
        if (_missionData._introLines != null)
        {
            foreach (MissionIntroLine line in _missionData._introLines)
            {
                _missionUI.ShowSubtitle(line.subtitle);

                if (line.voice != null && _introAudioSource != null)
                {
                    _introAudioSource.PlayOneShot(line.voice);
                    yield return new WaitForSecondsRealtime(line.voice.length);
                }
                else
                {
                    yield return new WaitForSecondsRealtime(line.durationWithoutVoice);
                }

                _missionUI.HideSubtitle();
                yield return new WaitForSecondsRealtime(line.gapAfter);
            }
        }
        float elapsed = Time.realtimeSinceStartup - startTime;
        float remaining = _missionStartDelay - elapsed;

        if (remaining > 0f) yield return new WaitForSecondsRealtime(remaining);

        _missionUI.HideSubtitle();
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
        if (objective.enableEnemyManagerOnStart) SetEnemyManagerActive(true);
   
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
        HandleMothershipObjectiveStarted();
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
        if (_objectiveIndex < _missionData._objectives.Length)
        {
            MissionObjective objective =_missionData._objectives[_objectiveIndex];
            if (objective.disableEnemyManagerOnComplete) SetEnemyManagerActive(false);
        }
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
        LoadingScreenLoader.Load(_nextMission);
    }
    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        LoadingScreenLoader.Load("MainMenu");
    }
    void SetEnemyManagerActive(bool active)
    {
        if (_enemyShipManager == null) return;
        _enemyShipManager.gameObject.SetActive(active);
    }
    void HandleMothershipObjectiveStarted()
    {
        if (_mothership == null) return;
        if (_objectiveIndex >= _missionData._objectives.Length) return;

        string currentID =_missionData._objectives[_objectiveIndex].objectiveID;
        if (!string.IsNullOrEmpty(_mothershipMoveObjectiveID) &&
            currentID == _mothershipMoveObjectiveID)
        {
            if (_mothershipDestination != null)
            {
                _mothership.BeginMovement(_mothershipDestination);
            }
        }
        if (!string.IsNullOrEmpty(_mothershipSupportObjectiveID) && currentID == _mothershipSupportObjectiveID)
        {
            _mothership.SetSupportMissilesEnabled(true);
        }
        if (!string.IsNullOrEmpty(_mothershipBossCombatObjectiveID) && currentID == _mothershipBossCombatObjectiveID)
        {
            if (_mothershipBossTarget != null)
            {
                _mothership.StartBossCombat(_mothershipBossTarget);
            }
        }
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
