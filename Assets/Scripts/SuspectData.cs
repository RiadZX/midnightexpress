using UnityEngine;

[CreateAssetMenu(menuName = "Game/Suspect Data", fileName = "SuspectData")]
public class SuspectData : ScriptableObject
{
    [SerializeField] private string suspectId = "suspect_id";
    [SerializeField] private string displayName = "Suspect Name";
    [SerializeField, TextArea(2, 6)] private string bio = "Suspect bio";
    [SerializeField] private Sprite portrait;

    public string SuspectId => suspectId;
    public string DisplayName => displayName;
    public string Bio => bio;
    public Sprite Portrait => portrait;
}

