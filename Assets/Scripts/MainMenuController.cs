using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

// Auto-bootstrapping main menu overlay. Shows on game start, halts the player,
// and reveals the gameplay when "Start" is pressed.
public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameTitle = "THE MIDNIGHT EXPRESS";
    [SerializeField] private string gameSubtitle = "A Mystery Aboard the Night Train";
    [SerializeField] private string startButtonLabel = "Begin the Journey";
    [SerializeField] private string quitButtonLabel = "Disembark";

    private GameObject root;
    private PlayerController playerController;
    private Button defaultSelectedButton;
    private bool isOpen;

    public static MainMenuController EnsureInScene()
    {
        MainMenuController existing = SceneAutoBootstrap.ResolveIfNull<MainMenuController>(null);
        if (existing != null)
        {
            return existing;
        }
        GameObject go = new GameObject("MainMenuController", typeof(MainMenuController));
        return go.GetComponent<MainMenuController>();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BootstrapOnSceneLoad()
    {
        EnsureInScene();
    }

    private void Awake()
    {
        BuildUI();
        ShowMenu();
    }

    private void BuildUI()
    {
        if (root != null)
        {
            return;
        }

        GameObject canvasGO = new GameObject("MainMenuCanvas",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Translucent backdrop — lets the train scenery and shake show through faintly.
        GameObject backdrop = new GameObject("Backdrop", typeof(RectTransform), typeof(Image));
        backdrop.transform.SetParent(canvasGO.transform, false);
        RectTransform backdropRect = backdrop.GetComponent<RectTransform>();
        backdropRect.anchorMin = Vector2.zero;
        backdropRect.anchorMax = Vector2.one;
        backdropRect.offsetMin = Vector2.zero;
        backdropRect.offsetMax = Vector2.zero;
        Image backdropImage = backdrop.GetComponent<Image>();
        backdropImage.color = new Color(0.04f, 0.02f, 0.03f, 0.78f);
        backdropImage.raycastTarget = true;

        // Decorative top and bottom brass strips that frame the entire menu.
        BuildEdgeStrip(backdrop.transform, "TopStrip", new Vector2(0.5f, 1f),
            new Vector2(0f, 0f), 12f, TrainTheme.Brass);
        BuildEdgeStrip(backdrop.transform, "BottomStrip", new Vector2(0.5f, 0f),
            new Vector2(0f, 0f), 12f, TrainTheme.Brass);

        // Title
        TextMeshProUGUI title = CreateText(backdrop.transform, "Title", gameTitle, 110f,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(-700f, 100f), new Vector2(700f, 260f),
            TextAlignmentOptions.Center);
        title.fontStyle = FontStyles.Bold;
        title.color = TrainTheme.Brass;
        title.enableAutoSizing = true;
        title.fontSizeMin = 60f;
        title.fontSizeMax = 110f;

        // Brass dividers flanking a small ornament gap above and below the subtitle.
        BuildHorizontalRule(backdrop.transform, "RuleAbove",
            new Vector2(-260f, 50f), new Vector2(260f, 54f), TrainTheme.Brass);
        BuildHorizontalRule(backdrop.transform, "RuleBelow",
            new Vector2(-260f, -10f), new Vector2(260f, -6f), TrainTheme.Brass);

        // Subtitle
        TextMeshProUGUI subtitle = CreateText(backdrop.transform, "Subtitle", gameSubtitle, 32f,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(-700f, 0f), new Vector2(700f, 50f),
            TextAlignmentOptions.Center);
        subtitle.color = TrainTheme.TextParchment;
        subtitle.fontStyle = FontStyles.Italic;

        // Start button — large, brass, prominent.
        Button startBtn = CreateButton(backdrop.transform, "StartButton", startButtonLabel,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(-220f, -180f), new Vector2(220f, -100f),
            TrainTheme.Brass, TrainTheme.BrassBright, TrainTheme.TextOnBrass, true, 30f);
        startBtn.onClick.AddListener(StartGame);
        defaultSelectedButton = startBtn;

        // Quit button — smaller, walnut, secondary.
        Button quitBtn = CreateButton(backdrop.transform, "QuitButton", quitButtonLabel,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(-150f, -260f), new Vector2(150f, -210f),
            TrainTheme.WoodDark, TrainTheme.PanelLight, TrainTheme.TextCream, false, 22f);
        quitBtn.onClick.AddListener(QuitGame);

        // Footer hint
        TextMeshProUGUI footer = CreateText(backdrop.transform, "Footer", "— 1924, somewhere on the rails —", 20f,
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(-400f, 30f), new Vector2(400f, 60f),
            TextAlignmentOptions.Center);
        footer.color = TrainTheme.TextSubtle;
        footer.fontStyle = FontStyles.Italic;

        root = backdrop;
    }

    private void BuildEdgeStrip(Transform parent, string name, Vector2 anchor,
        Vector2 offsetCenter, float thickness, Color color)
    {
        GameObject strip = new GameObject(name, typeof(RectTransform), typeof(Image));
        strip.transform.SetParent(parent, false);
        RectTransform rt = strip.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, anchor.y);
        rt.anchorMax = new Vector2(1f, anchor.y);
        rt.pivot = anchor;
        rt.sizeDelta = new Vector2(0f, thickness);
        rt.anchoredPosition = offsetCenter;
        Image img = strip.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
    }

    private void BuildHorizontalRule(Transform parent, string name,
        Vector2 offsetMin, Vector2 offsetMax, Color color)
    {
        GameObject rule = new GameObject(name, typeof(RectTransform), typeof(Image));
        rule.transform.SetParent(parent, false);
        RectTransform rt = rule.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
        Image img = rule.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
    }

    private Button CreateButton(Transform parent, string name, string label,
        Vector2 anchorMin, Vector2 anchorMax,
        Vector2 offsetMin, Vector2 offsetMax,
        Color normal, Color highlight, Color textColor, bool bold, float fontSize)
    {
        GameObject buttonGO = new GameObject(name,
            typeof(RectTransform), typeof(Image), typeof(Button));
        buttonGO.transform.SetParent(parent, false);
        RectTransform rt = buttonGO.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
        Image img = buttonGO.GetComponent<Image>();
        img.color = normal;
        Button btn = buttonGO.GetComponent<Button>();
        btn.targetGraphic = img;
        ColorBlock colors = btn.colors;
        colors.normalColor = normal;
        colors.highlightedColor = highlight;
        colors.pressedColor = new Color(normal.r * 0.8f, normal.g * 0.8f, normal.b * 0.8f, normal.a);
        colors.selectedColor = highlight;
        btn.colors = colors;

        TextMeshProUGUI lbl = CreateText(buttonGO.transform, "Label", label, fontSize,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            TextAlignmentOptions.Center);
        lbl.color = textColor;
        if (bold)
        {
            lbl.fontStyle = FontStyles.Bold;
        }
        return btn;
    }

    private static TextMeshProUGUI CreateText(Transform parent, string name, string text, float fontSize,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax,
        TextAlignmentOptions alignment)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.fontSize = fontSize;
        tmp.alignment = alignment;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
        tmp.text = text;
        if (tmp.font == null)
        {
            tmp.font = TMP_Settings.defaultFontAsset;
        }
        return tmp;
    }

    private void ShowMenu()
    {
        if (isOpen)
        {
            return;
        }

        playerController = SceneAutoBootstrap.ResolveIfNull(playerController);
        if (playerController != null)
        {
            playerController.HaltMovement();
        }

        if (root != null)
        {
            root.SetActive(true);
        }

        if (EventSystem.current != null && defaultSelectedButton != null)
        {
            EventSystem.current.SetSelectedGameObject(defaultSelectedButton.gameObject);
        }
        isOpen = true;
    }

    public void StartGame()
    {
        if (root != null)
        {
            root.SetActive(false);
        }

        if (playerController != null)
        {
            playerController.RestoreMovement();
        }

        if (SpeedrunTimerController.Instance != null)
        {
            SpeedrunTimerController.Instance.StartTimer();
        }

        isOpen = false;
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
