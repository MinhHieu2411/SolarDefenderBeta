using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MissionUI : MonoBehaviour
{
    [Header("Objective Brief")]
    [SerializeField] GameObject _briefPanel;
    [SerializeField] TMP_Text _objectiveCount;
    [SerializeField] TMP_Text _objectiveTitle;
    [SerializeField] TMP_Text _description;
    [SerializeField] TMP_Text _instruction;
    [SerializeField] TMP_Text _hint;

    [Header("Objective Tracker")]
    [SerializeField] GameObject _trackerPanel;
    [SerializeField] TMP_Text _trackerLabel;
    [SerializeField] TMP_Text _trackerTitle;
    [SerializeField] TMP_Text _progressText;

    [Header("Mission Result")]
    [SerializeField] GameObject _resultPanel;
    [SerializeField] TMP_Text _resultTitle;
    [SerializeField] TMP_Text _resultDescription;

    [Header("Mission Introduction")]
    [SerializeField] GameObject _subtitlePanel;
    [SerializeField] TMP_Text _subtitleText;
    public void Init()
    {
        _briefPanel.SetActive(false);
        _trackerPanel.SetActive(false);
        _resultPanel.SetActive(false);
        _subtitlePanel.SetActive(false);
    }
    public void ShowBrief(MissionObjective objective, int currentIndex, int totalObjectivess)
    {
        _briefPanel.SetActive(true);
        _trackerPanel.SetActive(false);
        _resultPanel.SetActive(false);

        _objectiveCount.text = $"OBJECTIVE {currentIndex:00} / {totalObjectivess:00}";
        _objectiveTitle.text = objective.objectiveTitle;
        _description.text = objective.description;
        _instruction.text = objective.instruction;
        _hint.text = objective.hint;
    }
    public void CloseBrief()
    {
        _briefPanel.SetActive(false);
        _trackerPanel.SetActive(true);
    }
    public void UpdateTracker(MissionObjective objective, int currentProgress)
    {
        _trackerPanel.SetActive(true);
        _trackerLabel.text = objective.objectiveTitle;
        _trackerTitle.text = objective.hint;
        _progressText.text = $" Progress: {currentProgress}/{objective.requiredAmount}";
    }
    public void ShowCompleted()
    {
        _briefPanel.SetActive(false);
        _trackerPanel.SetActive(false);

        _resultPanel.SetActive(true);
        _resultTitle.text = "MISSION COMPLETED!";
        _resultDescription.text = "Well-done! You finished all objectives!";
    }
    public void ShowFailed(string reason)
    {

        _briefPanel.SetActive(false);
        _trackerPanel.SetActive(false);

        _resultPanel.SetActive(true);
        _resultTitle.text = "MISSION FAILED!";
        _resultDescription.text = reason;
    }
    public void ShowSubtitle(string message)
    {
        _subtitlePanel.SetActive(true);
        _subtitleText.text = message;
    }

    public void HideSubtitle()
    {
        _subtitlePanel.SetActive(false);
    }
}
