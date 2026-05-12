using UnityEngine;

// Auto-loads music.mp3 from any Resources folder and plays it as a looping background track.
// Sits below the procedural train chugs in the mix so the chug-chug stays prominent.
public class BackgroundMusicController : MonoBehaviour
{
    [Header("Mix")]
    [Tooltip("Lower than TrainAudioController.volume (~0.28) so the train sounds stay louder.")]
    [SerializeField, Range(0f, 1f)] private float volume = 0.28f;
    [SerializeField] private bool loop = true;
    [SerializeField] private bool playOnAwake = true;

    [Header("Resource")]
    [Tooltip("Resource path inside any Resources/ folder. Default: \"music\" → loads Resources/music.* (mp3/wav/ogg).")]
    [SerializeField] private string resourcePath = "music";

    private AudioSource source;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (Object.FindFirstObjectByType<BackgroundMusicController>(FindObjectsInactive.Include) != null)
        {
            return;
        }
        GameObject host = new GameObject("BackgroundMusic");
        DontDestroyOnLoad(host);
        host.AddComponent<BackgroundMusicController>();
    }

    private void Awake()
    {
        AudioClip clip = Resources.Load<AudioClip>(resourcePath);
        if (clip == null)
        {
            Debug.LogWarning("[BackgroundMusicController] Could not load AudioClip at Resources/" + resourcePath
                + ". Make sure the file lives inside any folder named \"Resources\" in your Assets.");
            return;
        }

        source = gameObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = loop;
        source.volume = volume;
        source.spatialBlend = 0f;
        source.playOnAwake = false;
        source.priority = 192; // lower priority than effects (default 128)
        if (playOnAwake)
        {
            source.Play();
        }
    }

    private void Update()
    {
        if (source != null && Mathf.Abs(source.volume - volume) > 0.001f)
        {
            source.volume = volume;
        }
    }
}
