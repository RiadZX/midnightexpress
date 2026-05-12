using System;
using System.Collections.Generic;
using UnityEngine;

public class ClueInventory : MonoBehaviour
{
    public static ClueInventory Instance { get; private set; }

    public event Action<ClueData> OnClueAdded;
    public event Action OnInventoryChanged;

    private readonly List<ClueData> foundClues = new List<ClueData>();
    private readonly HashSet<string> foundIds = new HashSet<string>();

    public IReadOnlyList<ClueData> FoundClues => foundClues;
    public int Count => foundClues.Count;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BootstrapOnSceneLoad()
    {
        if (Instance != null)
        {
            return;
        }

        ClueInventory existing = SceneAutoBootstrap.ResolveIfNull<ClueInventory>(null);
        if (existing != null)
        {
            return;
        }

        new GameObject("ClueInventory", typeof(ClueInventory));
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            SceneAutoBootstrap.WarnMissingOnce(this, "Singleton", "Duplicate ClueInventory found. Keep only one in the scene.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool TryAddClue(ClueData clue)
    {
        if (clue == null || string.IsNullOrWhiteSpace(clue.ClueId))
        {
            return false;
        }

        if (foundIds.Contains(clue.ClueId))
        {
            return false;
        }

        foundIds.Add(clue.ClueId);
        foundClues.Add(clue);

        OnClueAdded?.Invoke(clue);
        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool HasClue(ClueData clue)
    {
        return clue != null && foundIds.Contains(clue.ClueId);
    }
}


