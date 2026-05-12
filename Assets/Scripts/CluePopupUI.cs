using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CluePopupUI : MonoBehaviour
{
    [SerializeField] private GameObject root;
    [SerializeField] private Image clueImage;
    [SerializeField] private TMP_Text clueTitle;
    [SerializeField] private TMP_Text clueDescription;
    [SerializeField] private Button closeButton;
    [SerializeField] private PlayerController playerController;

    private CanvasGroup canvasGroup;
    private Canvas parentCanvas;
    private bool isOpen;

    public static CluePopupUI EnsureInScene()
    {
        CluePopupUI existing = SceneAutoBootstrap.ResolveIfNull<CluePopupUI>(null);
        if (existing != null)
        {
            return existing;
        }

        GameObject go = new GameObject("CluePopupUI", typeof(CluePopupUI));
        return go.GetComponent<CluePopupUI>();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BootstrapOnSceneLoad()
    {
        EnsureInScene();
    }

    private void Awake()
    {
        EnsureUI();

        if (root == null)
        {
            root = gameObject;
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(Hide);
        }

        playerController = SceneAutoBootstrap.ResolveIfNull(playerController);
        canvasGroup = root.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = root.AddComponent<CanvasGroup>();
        }

        parentCanvas = root.GetComponentInParent<Canvas>(true);

        Hide();
    }

    private void EnsureUI()
    {
        if (root != null)
        {
            return;
        }

        GameObject canvasGO = new GameObject("CluePopupCanvas",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 60;
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject backdrop = new GameObject("Backdrop", typeof(RectTransform), typeof(Image));
        backdrop.transform.SetParent(canvasGO.transform, false);
        RectTransform backdropRect = backdrop.GetComponent<RectTransform>();
        backdropRect.anchorMin = Vector2.zero;
        backdropRect.anchorMax = Vector2.one;
        backdropRect.offsetMin = Vector2.zero;
        backdropRect.offsetMax = Vector2.zero;
        Image backdropImage = backdrop.GetComponent<Image>();
        backdropImage.color = TrainTheme.Backdrop;
        backdropImage.raycastTarget = true;

        GameObject panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(backdrop.transform, false);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(760f, 760f);
        panelRect.anchoredPosition = Vector2.zero;
        Image panelImage = panel.GetComponent<Image>();
        panelImage.color = TrainTheme.PanelDark;

        GameObject borderOuter = new GameObject("BorderOuter", typeof(RectTransform), typeof(Image));
        borderOuter.transform.SetParent(panel.transform, false);
        RectTransform borderOuterRect = borderOuter.GetComponent<RectTransform>();
        borderOuterRect.anchorMin = Vector2.zero;
        borderOuterRect.anchorMax = Vector2.one;
        borderOuterRect.offsetMin = new Vector2(-4f, -4f);
        borderOuterRect.offsetMax = new Vector2(4f, 4f);
        borderOuter.transform.SetAsFirstSibling();
        Image borderOuterImage = borderOuter.GetComponent<Image>();
        borderOuterImage.color = TrainTheme.Brass;
        borderOuterImage.raycastTarget = false;

        GameObject borderInner = new GameObject("BorderInner", typeof(RectTransform), typeof(Image));
        borderInner.transform.SetParent(panel.transform, false);
        RectTransform borderInnerRect = borderInner.GetComponent<RectTransform>();
        borderInnerRect.anchorMin = Vector2.zero;
        borderInnerRect.anchorMax = Vector2.one;
        borderInnerRect.offsetMin = new Vector2(10f, 10f);
        borderInnerRect.offsetMax = new Vector2(-10f, -10f);
        Image borderInnerImage = borderInner.GetComponent<Image>();
        borderInnerImage.color = new Color(0f, 0f, 0f, 0f);
        Outline borderInnerOutline = borderInner.AddComponent<Outline>();
        borderInnerOutline.effectColor = TrainTheme.BrassFade;
        borderInnerOutline.effectDistance = new Vector2(1.5f, -1.5f);

        GameObject headerBar = new GameObject("Header", typeof(RectTransform), typeof(Image));
        headerBar.transform.SetParent(panel.transform, false);
        RectTransform headerRect = headerBar.GetComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0f, 1f);
        headerRect.anchorMax = new Vector2(1f, 1f);
        headerRect.pivot = new Vector2(0.5f, 1f);
        headerRect.sizeDelta = new Vector2(0f, 80f);
        headerRect.anchoredPosition = Vector2.zero;
        Image headerImage = headerBar.GetComponent<Image>();
        headerImage.color = TrainTheme.Brass;
        headerImage.raycastTarget = false;

        TextMeshProUGUI headerText = CreateText(headerBar.transform, "HeaderText", "EVIDENCE RECOVERED", 32f,
            Vector2.zero, Vector2.one, new Vector2(24f, 0f), new Vector2(-24f, 0f),
            TextAlignmentOptions.Center);
        headerText.color = TrainTheme.TextOnBrass;
        headerText.fontStyle = FontStyles.Bold;

        // Brass frame — built as the parent so it renders BEHIND the clue image.
        // (Unity UI: parents render first, children render on top — making the
        //  frame a child painted a solid brass square over the image.)
        GameObject imageFrame = new GameObject("ImageFrame", typeof(RectTransform), typeof(Image));
        imageFrame.transform.SetParent(panel.transform, false);
        RectTransform frameRect = imageFrame.GetComponent<RectTransform>();
        frameRect.anchorMin = new Vector2(0.5f, 1f);
        frameRect.anchorMax = new Vector2(0.5f, 1f);
        frameRect.pivot = new Vector2(0.5f, 1f);
        frameRect.sizeDelta = new Vector2(352f, 352f);
        frameRect.anchoredPosition = new Vector2(0f, -104f);
        Image frameImage = imageFrame.GetComponent<Image>();
        frameImage.color = TrainTheme.Brass;
        frameImage.raycastTarget = false;

        GameObject imageGO = new GameObject("ClueImage", typeof(RectTransform), typeof(Image));
        imageGO.transform.SetParent(imageFrame.transform, false);
        RectTransform imageRect = imageGO.GetComponent<RectTransform>();
        imageRect.anchorMin = Vector2.zero;
        imageRect.anchorMax = Vector2.one;
        imageRect.offsetMin = new Vector2(6f, 6f);
        imageRect.offsetMax = new Vector2(-6f, -6f);
        clueImage = imageGO.GetComponent<Image>();
        clueImage.color = Color.white;
        clueImage.preserveAspect = true;
        clueImage.enabled = false;

        clueTitle = CreateText(panel.transform, "ClueTitle", "Clue Name", 38f,
            new Vector2(0f, 1f), new Vector2(1f, 1f),
            new Vector2(40f, -490f), new Vector2(-40f, -460f),
            TextAlignmentOptions.Center);
        clueTitle.fontStyle = FontStyles.Bold;
        clueTitle.color = TrainTheme.TextCream;

        clueDescription = CreateText(panel.transform, "ClueDescription",
            "Clue description goes here.", 26f,
            new Vector2(0f, 0f), new Vector2(1f, 1f),
            new Vector2(40f, 110f), new Vector2(-40f, -540f),
            TextAlignmentOptions.TopLeft);
        clueDescription.textWrappingMode = TextWrappingModes.Normal;
        clueDescription.color = TrainTheme.TextCream;
        clueDescription.lineSpacing = 8f;

        GameObject buttonGO = new GameObject("CloseButton",
            typeof(RectTransform), typeof(Image), typeof(Button));
        buttonGO.transform.SetParent(panel.transform, false);
        RectTransform buttonRect = buttonGO.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0f);
        buttonRect.anchorMax = new Vector2(0.5f, 0f);
        buttonRect.pivot = new Vector2(0.5f, 0f);
        buttonRect.sizeDelta = new Vector2(240f, 60f);
        buttonRect.anchoredPosition = new Vector2(0f, 30f);
        Image buttonImage = buttonGO.GetComponent<Image>();
        buttonImage.color = TrainTheme.Brass;
        closeButton = buttonGO.GetComponent<Button>();
        closeButton.targetGraphic = buttonImage;
        ColorBlock colors = closeButton.colors;
        colors.normalColor = TrainTheme.Brass;
        colors.highlightedColor = TrainTheme.BrassBright;
        colors.pressedColor = TrainTheme.BrassDark;
        colors.selectedColor = TrainTheme.BrassBright;
        closeButton.colors = colors;

        TextMeshProUGUI buttonText = CreateText(buttonGO.transform, "Label", "Continue", 26f,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            TextAlignmentOptions.Center);
        buttonText.color = TrainTheme.TextOnBrass;
        buttonText.fontStyle = FontStyles.Bold;

        root = backdrop;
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

    public void Show(ClueData clue)
    {
        if (clue == null || root == null)
        {
            if (root == null)
            {
                SceneAutoBootstrap.WarnMissingOnce(this, nameof(root), "Popup cannot open without a root GameObject.");
            }
            return;
        }

        if (clueTitle != null)
        {
            clueTitle.text = clue.ClueName;
        }

        if (clueDescription != null)
        {
            clueDescription.text = clue.Description;
        }

        if (clueImage != null)
        {
            Sprite shown = clue.PopupImage;
            clueImage.sprite = shown;
            clueImage.enabled = shown != null;
        }

        if (isOpen)
        {
            return;
        }

        root.SetActive(true);
        root.transform.SetAsLastSibling();

        if (parentCanvas != null)
        {
            parentCanvas.overrideSorting = true;
            parentCanvas.sortingOrder = Mathf.Max(parentCanvas.sortingOrder, 2000);
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }

        if (playerController != null)
        {
            playerController.HaltMovement();
        }

        isOpen = true;
    }

    public void Hide()
    {
        if (root != null)
        {
            root.SetActive(false);
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        if (!isOpen)
        {
            return;
        }

        if (playerController != null)
        {
            playerController.RestoreMovement();
        }

        isOpen = false;
    }
}
