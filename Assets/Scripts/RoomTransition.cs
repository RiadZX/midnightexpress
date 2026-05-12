using System.Collections;
using UnityEngine;

// Drop this on a trigger box at the edge of your train cars.
// Ensure the collider has 'Is Trigger' checked.
[RequireComponent(typeof(Collider2D))]
public class RoomTransition : MonoBehaviour
{
    [Header("Destination")]
    [Tooltip("The transform marker the player will teleport to.")]
    [SerializeField] private Transform destinationPoint;
    [Tooltip("Optional camera snap target (for room center). If empty, camera snaps to destination point.")]
    [SerializeField] private Transform roomCenterPoint;

    [Header("Settings")]
    [SerializeField] private bool useFade = true;
    [SerializeField] private float fadeOutDuration = 0.3f;
    [SerializeField] private float fadeInDuration = 0.3f;
    [SerializeField] private Color fadeColor = Color.black;

    [Tooltip("If true and a main camera exists, it snaps to room center (or destination if no room center is set).")]
    [SerializeField] private bool snapCamera = true;

    private bool isTransitioning = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isTransitioning) return;

        // Try to get player controller directly
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null && destinationPoint != null)
        {
            StartCoroutine(TransitionRoutine(player));
        }
    }

    private IEnumerator TransitionRoutine(PlayerController player)
    {
        isTransitioning = true;
        
        // Lock player from moving and zero their velocity so they don't slide
        player.HaltMovement();

        if (useFade)
        {
            // The lazy singleton automatically generates itself
            yield return SimpleFadeManager.Instance.FadeOut(fadeOutDuration, fadeColor);
        }
        else
        {
            // Tiny delay just to ensure the logic runs smoothly and feels impactful
            yield return new WaitForSeconds(fadeOutDuration);
        }

        // Teleport the player
        player.transform.position = destinationPoint.position;

        // Optional: snap the 2D camera to room center, or fallback to destination point.
        if (snapCamera && Camera.main != null)
        {
            Vector2 cameraTarget = roomCenterPoint != null ? (Vector2)roomCenterPoint.position : (Vector2)destinationPoint.position;
            Vector3 camPos = Camera.main.transform.position;
            Camera.main.transform.position = new Vector3(cameraTarget.x, cameraTarget.y, camPos.z);
        }

        if (useFade)
        {
            yield return SimpleFadeManager.Instance.FadeIn(fadeInDuration);
        }

        // Restore movement
        player.RestoreMovement();
        isTransitioning = false;
    }
}
