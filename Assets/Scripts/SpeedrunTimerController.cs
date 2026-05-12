using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Auto-bootstrapping speedrun timer. Hidden until StartTimer() is called
// (from the main menu's Begin button); stops on game over.
public class SpeedrunTimerController : MonoBehaviour
{
    public static SpeedrunTimerController Instance { get; private set; }

    private GameObject root;
    private TMP_Text timerText;
    private float elapsed;
    private bool isRunning;

    public float ElapsedSeconds => elapsed;
    public bool IsRunning => isRunning;
    public string FormattedTime => FormatTime(elapsed);

    public static SpeedrunTimerController EnsureInScene()
    {
        SpeedrunTimerController existing = SceneAutoBootstrap.ResolveIfNull<SpeedrunTimerController>(null);
        if (existing != null)
        {
            return existing;
        }
        GameObject go = new GameObject("SpeedrunTimer", typeof(SpeedrunTimerController));
        return go.GetComponent<SpeedrunTimerController>();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        EnsureInScene();
    }

    private void Awake()
    {
        Instance = this;
        BuildUI();
        if (root != null)
        {
            root.SetActive(false);
        }
    }

    private void Update()
    {
        if (!isRunning)
        {
            return;
        }
        elapsed += Time.deltaTime;
        UpdateDisplay();
    }

    public void StartTimer()
    {
        elapsed = 0f;
        isRunning = true;
        if (root != null)
        {
            root.SetActive(true);
        }
        UpdateDisplay();
    }

    public void StopTimer()
    {
        isRunning = false;
        UpdateDisplay();
    }

    public void HideTimer()
    {
        if (root != null)
        {
            root.SetActive(false);
        }
    }

    private void UpdateDisplay()
    {
        if (timerText != null)
        {
            timerText.text = FormatTime(elapsed);
        }
    }

    public static string FormatTime(float seconds)
    {
        if (seconds < 0f) seconds = 0f;
        int totalMinutes = Mathf.FloorToInt(seconds / 60f);
        int hours = totalMinutes / 60;
        int mins = totalMinutes % 60;
        int secs = Mathf.FloorToInt(seconds % 60f);
        int ms = Mathf.FloorToInt((seconds * 1000f) % 1000f);

        if (hours > 0)
        {
            return string.Format("{0}:{1:00}:{2:00}.{3:000}", hours, mins, secs, ms);
        }
        return string.Format("{0:00}:{1:00}.{2:000}", mins, secs, ms);
    }

    private void BuildUI()
    {
        GameObject canvasGO = new GameObject("SpeedrunTimerCanvas",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasGO.transform, false);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(1f, 1f);
        panelRect.anchorMax = new Vector2(1f, 1f);
        panelRect.pivot = new Vector2(1f, 1f);
        panelRect.sizeDelta = new Vector2(280f, 70f);
        panelRect.anchoredPosition = new Vector2(-30f, -30f);
        Image panelImage = panel.GetComponent<Image>();
        panelImage.color = TrainTheme.PanelDark;
        panelImage.raycastTarget = false;

        GameObject border = new GameObject("Border", typeof(RectTransform), typeof(Image));
        border.transform.SetParent(panel.transform, false);
        RectTransform borderRect = border.GetComponent<RectTransform>();
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.offsetMin = new Vector2(-2f, -2f);
        borderRect.offsetMax = new Vector2(2f, 2f);
        border.transform.SetAsFirstSibling();
        Image borderImage = border.GetComponent<Image>();
        borderImage.color = TrainTheme.Brass;
        borderImage.raycastTarget = false;

        GameObject labelGO = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        labelGO.transform.SetParent(panel.transform, false);
        RectTransform labelRect = labelGO.GetComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0f, 1f);
        labelRect.anchorMax = new Vector2(1f, 1f);
        labelRect.offsetMin = new Vector2(12f, -28f);
        labelRect.offsetMax = new Vector2(-12f, -2f);
        TextMeshProUGUI label = labelGO.GetComponent<TextMeshProUGUI>();
        label.fontSize = 16f;
        label.alignment = TextAlignmentOptions.MidlineLeft;
        label.color = TrainTheme.Brass;
        label.text = "TIME";
        label.fontStyle = FontStyles.Bold;
        label.raycastTarget = false;
        if (label.font == null) label.font = TMP_Settings.defaultFontAsset;

        GameObject textGO = new GameObject("Time", typeof(RectTransform), typeof(TextMeshProUGUI));
        textGO.transform.SetParent(panel.transform, false);
        RectTransform textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(12f, 6f);
        textRect.offsetMax = new Vector2(-12f, -28f);
        timerText = textGO.GetComponent<TextMeshProUGUI>();
        timerText.fontSize = 32f;
        timerText.alignment = TextAlignmentOptions.MidlineLeft;
        timerText.color = TrainTheme.TextCream;
        timerText.fontStyle = FontStyles.Bold;
        timerText.text = "00:00.000";
        timerText.raycastTarget = false;
        if (timerText.font == null) timerText.font = TMP_Settings.defaultFontAsset;

        root = panel;
    }
}
