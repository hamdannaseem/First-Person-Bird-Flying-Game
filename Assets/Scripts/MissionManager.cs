using UnityEngine;
using System.Collections.Generic;
using System.Collections;

[System.Serializable]
public class Mission
{
    public string MissionName;
    public List<Objective> Objectives;
}
[System.Serializable]
public class Objective
{
    public string ObjectiveID;
    public ObjectiveType type;
    public string Description;
    public int Progress;
    public int Target;
    public Transform[] Targets;
    public bool IsComplete()
    {
        return Progress >= Target;
    }
}
public enum ObjectiveType
{
    Rescue,
    Antagonize,
    Collect
}
public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance;

    public Mission[] Missions;

    public Mission CurrentMission;
    int CurrentMissionIdx = 0;

    public Objective CurrentObjective;
    int CurrentObjectiveIdx = 0;
    bool Started;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        StartCoroutine(StartMissions());
    }
    IEnumerator StartMissions()
    {
        yield return new WaitForSeconds(3);
        StartMission(0);
    }
    void StartMission(int index)
    {
        CurrentMissionIdx = index;
        CurrentMission = Missions[index];
        CurrentObjectiveIdx = 0;
        CurrentObjective = CurrentMission.Objectives[0];
        HandleObjectiveUI();
    }
    public void UpdateObjective(string ObjectiveID, int amount = 1)
    {
        if (CurrentObjective.ObjectiveID != ObjectiveID)
        {
            return;
        }
        CurrentObjective.Progress += amount;
        if (CurrentObjective.IsComplete())
        {
            CompleteObjective();
        }
    }
    void CompleteObjective()
    {
        CurrentObjectiveIdx++;

        if (CurrentObjectiveIdx >= CurrentMission.Objectives.Count)
        {
            StartCoroutine(CompleteMission());
        }
        else
        {
            CurrentObjective = CurrentMission.Objectives[CurrentObjectiveIdx];
            HandleObjectiveUI();
        }
    }
    void HandleObjectiveUI()
    {
        UIManager.Instance.HandleObjectiveUI();
        UIManager.Instance.Remove();
        if (CurrentObjective.Targets != null)
        {
            foreach (Transform t in CurrentObjective.Targets)
            {
                UIManager.Instance.Add(t);
            }
        }
    }
    IEnumerator CompleteMission()
    {
        UIManager.Instance.HandleMissionCompletedUI();
        yield return new WaitForSeconds(3);
        CurrentMissionIdx++;
        if (CurrentMissionIdx < Missions.Length)
        {
            StartMission(CurrentMissionIdx);
        }
        else
        {
            EndGame();
        }
    }
    void EndGame()
    {
        UIManager.Instance.Remove();
        UIManager.Instance.HandleGoldUI();
        UIManager.Instance.HandleGameCompletedUI();
    }
}

