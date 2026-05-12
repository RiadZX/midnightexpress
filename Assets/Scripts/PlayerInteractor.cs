using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerInteractor : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private float interactRadius = 1.2f;
    [SerializeField] private LayerMask interactLayers = ~0;
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    public string CurrentPrompt { get; private set; }

    private void Awake()
    {
        InteractionPromptUI.EnsureInScene();
    }

    private void Update()
    {
        if (GameFlowManager.Instance != null && GameFlowManager.Instance.IsGameOver)
        {
            CurrentPrompt = string.Empty;
            return;
        }

        IInteractable target = FindClosestInteractable();
        CurrentPrompt = target != null && target.CanInteract ? target.InteractionLabel : string.Empty;

        if (target != null && target.CanInteract && WasInteractPressed())
        {
            target.Interact(this);
        }
    }

    private bool WasInteractPressed()
    {
        if (Input.GetKeyDown(interactKey))
        {
            return true;
        }
#if ENABLE_INPUT_SYSTEM
        Gamepad pad = Gamepad.current;
        if (pad != null && pad.buttonSouth.wasPressedThisFrame)
        {
            return true;
        }
#endif
        return false;
    }

    private IInteractable FindClosestInteractable()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRadius, interactLayers);
        IInteractable closest = null;
        float closestDistance = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            MonoBehaviour[] components = hit.GetComponentsInParent<MonoBehaviour>();
            foreach (MonoBehaviour component in components)
            {
                if (component is IInteractable interactable)
                {
                    float sqrDistance = ((Vector2)component.transform.position - (Vector2)transform.position).sqrMagnitude;
                    if (sqrDistance < closestDistance)
                    {
                        closestDistance = sqrDistance;
                        closest = interactable;
                    }
                }
            }
        }

        return closest;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
}

