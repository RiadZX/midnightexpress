using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InteractionPromptUI : MonoBehaviour
{
    [SerializeField] private PlayerInteractor interactor;
    [SerializeField] private GameObject root;
    [SerializeField] private TMP_Text promptText;
    [SerializeField] private string defaultPrefix = "[E] ";

    public static InteractionPromptUI EnsureInScene()
    {
        InteractionPromptUI existing = SceneAutoBootstrap.ResolveIfNull<InteractionPromptUI>(null);
        if (existing != null)
        {
            return existing;
        }

        GameObject go = new GameObject("InteractionPromptUI", typeof(InteractionPromptUI));
        return go.GetComponent<InteractionPromptUI>();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BootstrapOnSceneLoad()
    {
        InteractionPromptUI created = EnsureInScene();
        Debug.Log("[InteractionPromptUI] Bootstrap ran. Instance: " + (created != null ? created.name : "null"));
    }

    private void Awake()
    {
        interactor = SceneAutoBootstrap.ResolveIfNull(interactor);
        EnsureUI();

        if (interactor == null)
        {
            SceneAutoBootstrap.WarnMissingOnce(this, nameof(interactor), "Add PlayerInteractor to the player.");
        }
    }

    private void EnsureUI()
    {
        if (root != null && promptText != null)
        {
            return;
        }

        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            GameObject canvasGO = new GameObject("InteractionPromptCanvas",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
        }

        GameObject panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas.transform, false);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0f);
        panelRect.anchorMax = new Vector2(0.5f, 0f);
        panelRect.pivot = new Vector2(0.5f, 0f);
        panelRect.anchoredPosition = new Vector2(0f, 110f);
        panelRect.sizeDelta = new Vector2(440f, 72f);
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

        GameObject textGO = new GameObject("Prompt", typeof(RectTransform), typeof(TextMeshProUGUI));
        textGO.transform.SetParent(panel.transform, false);
        RectTransform textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(20f, 10f);
        textRect.offsetMax = new Vector2(-20f, -10f);
        TextMeshProUGUI tmp = textGO.GetComponent<TextMeshProUGUI>();
        tmp.fontSize = 30f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = TrainTheme.TextCream;
        tmp.fontStyle = FontStyles.Bold;
        tmp.raycastTarget = false;
        if (tmp.font == null)
        {
            tmp.font = TMP_Settings.defaultFontAsset;
        }

        root = panel;
        promptText = tmp;
        root.SetActive(false);
    }

    private void Update()
    {
        if (interactor == null || promptText == null || root == null)
        {
            return;
        }

        bool hasPrompt = !string.IsNullOrWhiteSpace(interactor.CurrentPrompt);
        root.SetActive(hasPrompt);
        if (hasPrompt)
        {
            promptText.text = defaultPrefix + interactor.CurrentPrompt;
        }
    }
}
