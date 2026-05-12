using UnityEngine;

// Procedurally generates a low-frequency "chug" sample on first run and plays it on a tempo
// that pairs up with TrainCameraShake's sway. No external audio assets needed.
public class TrainAudioController : MonoBehaviour
{
    [Header("Tempo")]
    [Tooltip("Seconds between chugs. Default ~0.55 pairs with the camera sway frequency.")]
    [SerializeField] private float chugInterval = 0.55f;
    [SerializeField, Range(0f, 1f)] private float volume = 0.16f;
    [SerializeField, Range(0f, 0.4f)] private float volumeJitter = 0.05f;

    [Header("Chug Sound Shape")]
    [Tooltip("Pitch of the fundamental tone in Hz.")]
    [SerializeField] private float toneFrequency = 78f;
    [Tooltip("How fast the chug decays (higher = shorter).")]
    [SerializeField] private float decayRate = 16f;
    [SerializeField] private float clipDuration = 0.20f;
    [SerializeField, Range(0f, 1f)] private float noiseMix = 0.45f;

    private AudioSource source;
    private AudioClip chugClip;
    private float nextChugTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (Object.FindFirstObjectByType<TrainAudioController>(FindObjectsInactive.Include) != null)
        {
            return;
        }
        Camera cam = Camera.main;
        GameObject host = cam != null
            ? cam.gameObject
            : new GameObject("TrainAudio");
        host.AddComponent<TrainAudioController>();
    }

    private void Start()
    {
        chugClip = GenerateChugClip();
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        nextChugTime = Time.time + chugInterval;
    }

    private void Update()
    {
        if (source == null || chugClip == null)
        {
            return;
        }
        if (Time.time >= nextChugTime)
        {
            float v = Mathf.Clamp01(volume + Random.Range(-volumeJitter, volumeJitter));
            source.PlayOneShot(chugClip, v);
            nextChugTime = Time.time + chugInterval;
        }
    }

    private AudioClip GenerateChugClip()
    {
        const int sampleRate = 44100;
        int sampleCount = Mathf.Max(64, Mathf.CeilToInt(sampleRate * clipDuration));
        float[] samples = new float[sampleCount];

        // Deterministic pseudo-random for the noise component so re-bakes are stable.
        System.Random rng = new System.Random(1337);

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Exp(-t * decayRate);

            float tone = Mathf.Sin(t * 2f * Mathf.PI * toneFrequency);
            float harmonic = Mathf.Sin(t * 2f * Mathf.PI * toneFrequency * 1.5f) * 0.4f;
            float noise = ((float)rng.NextDouble() * 2f - 1f) * noiseMix;

            samples[i] = (tone + harmonic + noise) * envelope * 0.7f;
        }

        AudioClip clip = AudioClip.Create("TrainChug", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
