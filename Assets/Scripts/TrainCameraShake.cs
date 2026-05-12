using UnityEngine;

// Subtle continuous camera shake to suggest train motion.
// Uses Perlin noise for organic jitter plus a slow vertical sway for the rocking rhythm.
// Auto-detects external position changes (e.g. RoomTransition snaps) and re-bases without drifting.
public class TrainCameraShake : MonoBehaviour
{
    [Header("High-frequency jitter (rails)")]
    [SerializeField, Range(0f, 0.3f)] private float jitterAmplitudeX = 0.04f;
    [SerializeField, Range(0f, 0.3f)] private float jitterAmplitudeY = 0.025f;
    [SerializeField, Range(0f, 30f)] private float jitterFrequencyX = 7f;
    [SerializeField, Range(0f, 30f)] private float jitterFrequencyY = 11f;

    [Header("Low-frequency sway (rocking)")]
    [SerializeField, Range(0f, 0.5f)] private float swayAmplitude = 0.05f;
    [SerializeField, Range(0f, 5f)] private float swayFrequency = 0.9f;

    private Vector3 baseWorldPosition;
    private Vector3 lastEndPosition;
    private float seedX;
    private float seedY;
    private bool initialized;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            return;
        }
        if (cam.GetComponent<TrainCameraShake>() != null)
        {
            return;
        }
        cam.gameObject.AddComponent<TrainCameraShake>();
    }

    private void Awake()
    {
        seedX = Random.Range(0f, 1000f);
        seedY = Random.Range(0f, 1000f);
    }

    private void LateUpdate()
    {
        // If something else moved the camera since last frame (room transition, follow camera, etc.),
        // recapture the base position so we don't fight it.
        if (!initialized || transform.position != lastEndPosition)
        {
            baseWorldPosition = transform.position;
            initialized = true;
        }

        float t = Time.time;
        float ox = (Mathf.PerlinNoise(seedX + t * jitterFrequencyX, 0f) - 0.5f) * 2f * jitterAmplitudeX;
        float oy = (Mathf.PerlinNoise(0f, seedY + t * jitterFrequencyY) - 0.5f) * 2f * jitterAmplitudeY;
        float swayY = Mathf.Sin(t * swayFrequency * Mathf.PI * 2f) * swayAmplitude;

        Vector3 offset = new Vector3(ox, oy + swayY, 0f);
        transform.position = baseWorldPosition + offset;
        lastEndPosition = transform.position;
    }
}
