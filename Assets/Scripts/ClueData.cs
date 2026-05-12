using UnityEngine;

[CreateAssetMenu(menuName = "Game/Clue Data", fileName = "ClueData")]
public class ClueData : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string clueId = "clue_id";
    [SerializeField] private string clueName = "Clue Name";

    [Header("Content")]
    [SerializeField, TextArea(3, 8)] private string description = "Description";
    [Tooltip("Sprite shown on the ground in the world. Used as the popup image too if no Popup Image is set.")]
    [SerializeField] private Sprite clueImage;
    [Tooltip("Optional detailed image shown in the inspect popup and journal detail. Falls back to Clue Image if empty.")]
    [SerializeField] private Sprite popupImage;

    [Header("Progression")]
    [SerializeField] private bool isKeyClue;

    public string ClueId => clueId;
    public string ClueName => clueName;
    public string Description => description;
    public Sprite ClueImage => clueImage;
    public Sprite PopupImage => popupImage != null ? popupImage : clueImage;
    public bool IsKeyClue => isKeyClue;
}

