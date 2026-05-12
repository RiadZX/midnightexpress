using UnityEngine;

public class ClueInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private ClueData clue;
    [SerializeField] private string interactionLabel = "Inspect Clue";
    [SerializeField] private CluePopupUI popupUI;

    public string InteractionLabel => interactionLabel;

    public bool CanInteract => clue != null;

    private void Awake()
    {
        popupUI = SceneAutoBootstrap.ResolveIfNull(popupUI);

        // Clues should be walk-through. Force any colliders on this object to be triggers.
        foreach (Collider2D col in GetComponents<Collider2D>())
        {
            col.isTrigger = true;
        }

        if (clue == null)
        {
            SceneAutoBootstrap.WarnMissingOnce(this, nameof(clue), "Assign a ClueData asset to this interactable.");
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }
        UnityEditor.EditorApplication.delayCall += DeferredUpdateEditorVisual;
    }

    private void DeferredUpdateEditorVisual()
    {
        if (this == null)
        {
            return;
        }
        UpdateEditorVisual();
    }

    public void UpdateEditorVisual()
    {
        if (clue == null)
        {
            return;
        }
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            sr = gameObject.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 1;
        }
        if (clue.ClueImage != null)
        {
            sr.sprite = clue.ClueImage;
        }
    }
#endif

    public void Interact(PlayerInteractor interactor)
    {
        if (clue == null || ClueInventory.Instance == null)
        {
            if (ClueInventory.Instance == null)
            {
                SceneAutoBootstrap.WarnMissingOnce(this, "ClueInventory.Instance", "Add one ClueInventory manager to the scene.");
            }
            return;
        }

        ClueInventory.Instance.TryAddClue(clue);

        popupUI = SceneAutoBootstrap.ResolveIfNull(popupUI);
        if (popupUI != null)
        {
            popupUI.Show(clue);
        }
        else
        {
            SceneAutoBootstrap.WarnMissingOnce(this, nameof(popupUI), "Add one CluePopupUI in the scene to show clue details.");
        }
    }
}


