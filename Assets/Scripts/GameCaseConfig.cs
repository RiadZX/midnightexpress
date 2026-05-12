using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Case Config", fileName = "GameCaseConfig")]
public class GameCaseConfig : ScriptableObject
{
    [Header("Suspects")]
    [SerializeField] private List<SuspectData> suspects = new List<SuspectData>();
    [SerializeField] private string murdererSuspectId = "suspect_id";

    [Header("Accusation Requirements")]
    [SerializeField] private int minimumCluesToAccuse = 3;
    [SerializeField] private List<ClueData> requiredKeyClues = new List<ClueData>();

    public IReadOnlyList<SuspectData> Suspects => suspects;
    public string MurdererSuspectId => murdererSuspectId;
    public int MinimumCluesToAccuse => minimumCluesToAccuse;
    public IReadOnlyList<ClueData> RequiredKeyClues => requiredKeyClues;
}

