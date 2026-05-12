using UnityEngine;

public class AccusationTerminal : MonoBehaviour, IInteractable
{
    [SerializeField] private string interactionLabel = "Accuse Murderer";
    [SerializeField] private AccusationUI accusationUI;

    public string InteractionLabel => interactionLabel;
    public bool CanInteract => GameFlowManager.Instance == null || !GameFlowManager.Instance.IsGameOver;

    private void Awake()
    {
        accusationUI = SceneAutoBootstrap.ResolveIfNull(accusationUI);
    }

    public void Interact(PlayerInteractor interactor)
    {
        if (accusationUI == null)
        {
            accusationUI = AccusationUI.EnsureInScene();
        }

        if (accusationUI != null)
        {
            accusationUI.Open();
        }
        else
        {
            SceneAutoBootstrap.WarnMissingOnce(this, nameof(accusationUI), "Could not auto-create AccusationUI. Check Console for errors.");
        }
    }
}


