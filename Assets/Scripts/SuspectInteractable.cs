using UnityEngine;

public class SuspectInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private SuspectData suspect;
    [SerializeField] private string interactionLabel = "Question Suspect";
    [SerializeField] private SuspectPopupUI popupUI;

    public string InteractionLabel => string.IsNullOrEmpty(interactionLabel) || suspect == null
        ? interactionLabel
        : interactionLabel + " — " + suspect.DisplayName;

    public bool CanInteract => suspect != null;

    private void Awake()
    {
        popupUI = SceneAutoBootstrap.ResolveIfNull(popupUI);
    }

    public void Interact(PlayerInteractor interactor)
    {
        if (suspect == null)
        {
            return;
        }

        if (popupUI == null)
        {
            popupUI = SuspectPopupUI.EnsureInScene();
        }

        if (popupUI != null)
        {
            popupUI.Show(suspect);
        }
        else
        {
            SceneAutoBootstrap.WarnMissingOnce(this, nameof(popupUI), "Could not auto-create SuspectPopupUI. Check Console for errors.");
        }
    }
}
