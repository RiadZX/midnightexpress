public interface IInteractable
{
    string InteractionLabel { get; }
    bool CanInteract { get; }
    void Interact(PlayerInteractor interactor);
}

