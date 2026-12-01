using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



[Serializable]
public class MissionIntroLine
{
    [TextArea(2, 4)]public string subtitle;
    public AudioClip voice;
    [Min(0f)]public float durationWithoutVoice = 2f;
    [Min(0f)]public float gapAfter = 0.3f;
}
[Serializable]
public class MissionObjective
{
    [Header("Identity")] public string objectiveID;
    [Header("Display")] public string objectiveTitle;
    [TextArea(3, 5)] public string description;
    [TextArea(3, 5)] public string instruction;
    public string hint;
    [Header("Completion")][Min(1)] public int requiredAmount = 1;
    
    [Header("Mission Events")]
    public bool enableEnemyManagerOnStart;
    public bool disableEnemyManagerOnComplete;
}
[CreateAssetMenu(fileName = "MissionData", menuName = "SolarDefenderBeta/MissionData", order = 3)]
public class MissionData : ScriptableObject
{
    [Header("Mission Information")] public string _missionID;
    public string _missionTitle;
    [TextArea(2, 5)] public string _missionDescription;
    [Header("Scene")] public string _sceneName;
    [Header("Mission Introduction")] public MissionIntroLine[] _introLines;
    [Header("Objectives")] public MissionObjective[] _objectives;
}
