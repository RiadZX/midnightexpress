using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SuspectPopupUI : MonoBehaviour
{
    [SerializeField] private GameObject root;
    [SerializeField] private Image portraitImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text bioText;
    [SerializeField] private Button closeButton;
    [SerializeField] private PlayerController playerController;

    private CanvasGroup canvasGroup;
    private bool isOpen;

    public static SuspectPopupUI EnsureInScene()
    {
        SuspectPopupUI existing = SceneAutoBootstrap.ResolveIfNull<SuspectPopupUI>(null);
        if (existing != null)
        {
            return existing;
        }

        GameObject go = new GameObject("SuspectPopupUI", typeof(SuspectPopupUI));
        return go.GetComponent<SuspectPopupUI>();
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

        Hide();
    }

    private void EnsureUI()
    {
        if (root != null)
        {
            return;
        }

        GameObject canvasGO = new GameObject("SuspectPopupCanvas",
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
        panelRect.sizeDelta = new Vector2(1100f, 760f);
        panelRect.anchoredPosition = Vector2.zero;
        Image panelImage = panel.GetComponent<Image>();
        panelImage.color = TrainTheme.PanelDark;

        GameObject border = new GameObject("Border", typeof(RectTransform), typeof(Image));
        border.transform.SetParent(panel.transform, false);
        RectTransform borderRect = border.GetComponent<RectTransform>();
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.offsetMin = new Vector2(-4f, -4f);
        borderRect.offsetMax = new Vector2(4f, 4f);
        border.transform.SetAsFirstSibling();
        Image borderImage = border.GetComponent<Image>();
        borderImage.color = TrainTheme.Brass;
        borderImage.raycastTarget = false;

        // Header bar
        GameObject header = new GameObject("Header", typeof(RectTransform), typeof(Image));
        header.transform.SetParent(panel.transform, false);
        RectTransform headerRect = header.GetComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0f, 1f);
        headerRect.anchorMax = new Vector2(1f, 1f);
        headerRect.pivot = new Vector2(0.5f, 1f);
        headerRect.sizeDelta = new Vector2(0f, 80f);
        headerRect.anchoredPosition = Vector2.zero;
        Image headerImage = header.GetComponent<Image>();
        headerImage.color = TrainTheme.Brass;
        headerImage.raycastTarget = false;

        TextMeshProUGUI headerText = CreateText(header.transform, "HeaderText", "PASSENGER DOSSIER", 32f,
            Vector2.zero, Vector2.one, new Vector2(24f, 0f), new Vector2(-24f, 0f),
            TextAlignmentOptions.Center);
        headerText.color = TrainTheme.TextOnBrass;
        headerText.fontStyle = FontStyles.Bold;

        const float portraitSize = 500f;
        const float gap = 36f;
        const float bottomBtnArea = 110f;
        const float topAfterHeader = 100f;

        // Portrait on the left
        GameObject portraitFrame = new GameObject("PortraitFrame", typeof(RectTransform), typeof(Image));
        portraitFrame.transform.SetParent(panel.transform, false);
        RectTransform pfRect = portraitFrame.GetComponent<RectTransform>();
        pfRect.anchorMin = new Vector2(0f, 1f);
        pfRect.anchorMax = new Vector2(0f, 1f);
        pfRect.pivot = new Vector2(0f, 1f);
        pfRect.sizeDelta = new Vector2(portraitSize + 12f, portraitSize + 12f);
        pfRect.anchoredPosition = new Vector2(34f, -(topAfterHeader));
        Image pfImage = portraitFrame.GetComponent<Image>();
        pfImage.color = TrainTheme.Brass;
        pfImage.raycastTarget = false;

        GameObject portraitGO = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
        portraitGO.transform.SetParent(portraitFrame.transform, false);
        RectTransform portraitRect = portraitGO.GetComponent<RectTransform>();
        portraitRect.anchorMin = Vector2.zero;
        portraitRect.anchorMax = Vector2.one;
        portraitRect.offsetMin = new Vector2(6f, 6f);
        portraitRect.offsetMax = new Vector2(-6f, -6f);
        portraitImage = portraitGO.GetComponent<Image>();
        portraitImage.color = TrainTheme.PanelInner;
        portraitImage.preserveAspect = true;

        // Name on the right of the portrait
        float rightX = 34f + portraitSize + 12f + gap;

        nameText = CreateText(panel.transform, "Name", "Suspect Name", 44f,
            new Vector2(0f, 1f), new Vector2(1f, 1f),
            new Vector2(rightX, -(topAfterHeader + 70f)), new Vector2(-34f, -(topAfterHeader)),
            TextAlignmentOptions.TopLeft);
        nameText.fontStyle = FontStyles.Bold;
        nameText.color = TrainTheme.TextCream;

        // Divider under name
        GameObject divider = new GameObject("Divider", typeof(RectTransform), typeof(Image));
        divider.transform.SetParent(panel.transform, false);
        RectTransform divRect = divider.GetComponent<RectTransform>();
        divRect.anchorMin = new Vector2(0f, 1f);
        divRect.anchorMax = new Vector2(1f, 1f);
        divRect.pivot = new Vector2(0.5f, 1f);
        divRect.sizeDelta = new Vector2(-(rightX + 34f) * 0.5f * 2f - rightX - 34f, 2f);
        // simpler: anchor stretched between rightX and -34f
        divRect.anchorMin = new Vector2(0f, 1f);
        divRect.anchorMax = new Vector2(1f, 1f);
        divRect.offsetMin = new Vector2(rightX, -(topAfterHeader + 78f));
        divRect.offsetMax = new Vector2(-34f, -(topAfterHeader + 76f));
        Image divImg = divider.GetComponent<Image>();
        divImg.color = TrainTheme.BrassFade;
        divImg.raycastTarget = false;

        // Scrollable bio area on the right under the name
        GameObject bioFrame = new GameObject("BioFrame", typeof(RectTransform), typeof(Image));
        bioFrame.transform.SetParent(panel.transform, false);
        RectTransform bfRect = bioFrame.GetComponent<RectTransform>();
        bfRect.anchorMin = new Vector2(0f, 0f);
        bfRect.anchorMax = new Vector2(1f, 1f);
        bfRect.offsetMin = new Vector2(rightX, bottomBtnArea);
        bfRect.offsetMax = new Vector2(-34f, -(topAfterHeader + 90f));
        Image bfImage = bioFrame.GetComponent<Image>();
        bfImage.color = TrainTheme.PanelInner;

        Transform bioContent;
        BuildScrollView(bioFrame.transform, "BioScroll", out bioContent);

        GameObject bioTextGO = new GameObject("BioText", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(ContentSizeFitter));
        bioTextGO.transform.SetParent(bioContent, false);
        RectTransform bioTextRect = bioTextGO.GetComponent<RectTransform>();
        bioTextRect.anchorMin = new Vector2(0f, 1f);
        bioTextRect.anchorMax = new Vector2(1f, 1f);
        bioTextRect.pivot = new Vector2(0.5f, 1f);
        bioTextRect.sizeDelta = new Vector2(-24f, 0f);
        bioText = bioTextGO.GetComponent<TextMeshProUGUI>();
        bioText.fontSize = 22f;
        bioText.alignment = TextAlignmentOptions.TopLeft;
        bioText.color = TrainTheme.TextParchment;
        bioText.textWrappingMode = TextWrappingModes.Normal;
        bioText.fontStyle = FontStyles.Italic;
        bioText.text = "No notes recorded.";
        bioText.raycastTarget = false;
        if (bioText.font == null)
        {
            bioText.font = TMP_Settings.defaultFontAsset;
        }
        ContentSizeFitter bioCsf = bioTextGO.GetComponent<ContentSizeFitter>();
        bioCsf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        bioCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Wire bio scroll content to size with text
        RectTransform bioContentRect = bioContent as RectTransform;
        if (bioContentRect != null)
        {
            ContentSizeFitter contentCsf = bioContent.gameObject.AddComponent<ContentSizeFitter>();
            contentCsf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            contentCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            VerticalLayoutGroup contentVlg = bioContent.gameObject.AddComponent<VerticalLayoutGroup>();
            contentVlg.padding = new RectOffset(12, 12, 12, 12);
            contentVlg.childAlignment = TextAnchor.UpperLeft;
            contentVlg.childControlWidth = true;
            contentVlg.childControlHeight = true;
            contentVlg.childForceExpandWidth = true;
            contentVlg.childForceExpandHeight = false;
        }

        // Close button at the bottom
        GameObject buttonGO = new GameObject("CloseButton",
            typeof(RectTransform), typeof(Image), typeof(Button));
        buttonGO.transform.SetParent(panel.transform, false);
        RectTransform buttonRect = buttonGO.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0f);
        buttonRect.anchorMax = new Vector2(0.5f, 0f);
        buttonRect.pivot = new Vector2(0.5f, 0f);
        buttonRect.sizeDelta = new Vector2(260f, 60f);
        buttonRect.anchoredPosition = new Vector2(0f, 30f);
        Image buttonImage = buttonGO.GetComponent<Image>();
        buttonImage.color = TrainTheme.Brass;
        closeButton = buttonGO.GetComponent<Button>();
        closeButton.targetGraphic = buttonImage;
        ColorBlock cb = closeButton.colors;
        cb.normalColor = TrainTheme.Brass;
        cb.highlightedColor = TrainTheme.BrassBright;
        cb.pressedColor = TrainTheme.BrassDark;
        cb.selectedColor = TrainTheme.BrassBright;
        closeButton.colors = cb;

        TextMeshProUGUI buttonText = CreateText(buttonGO.transform, "Label", "Leave", 26f,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            TextAlignmentOptions.Center);
        buttonText.color = TrainTheme.TextOnBrass;
        buttonText.fontStyle = FontStyles.Bold;

        root = backdrop;
    }

    private void BuildScrollView(Transform parent, string name, out Transform contentRoot)
    {
        GameObject scroll = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(ScrollRect));
        scroll.transform.SetParent(parent, false);
        RectTransform rect = scroll.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Image bg = scroll.GetComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0f);
        bg.raycastTarget = true;
        ScrollRect sr = scroll.GetComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.movementType = ScrollRect.MovementType.Clamped;
        sr.scrollSensitivity = 30f;

        GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
        viewport.transform.SetParent(scroll.transform, false);
        RectTransform vpRect = viewport.GetComponent<RectTransform>();
        vpRect.anchorMin = Vector2.zero;
        vpRect.anchorMax = Vector2.one;
        vpRect.offsetMin = Vector2.zero;
        vpRect.offsetMax = Vector2.zero;
        Image vpImage = viewport.GetComponent<Image>();
        vpImage.color = new Color(1f, 1f, 1f, 0.01f);
        Mask mask = viewport.GetComponent<Mask>();
        mask.showMaskGraphic = false;

        GameObject content = new GameObject("Content", typeof(RectTransform));
        content.transform.SetParent(viewport.transform, false);
        RectTransform cRect = content.GetComponent<RectTransform>();
        cRect.anchorMin = new Vector2(0f, 1f);
        cRect.anchorMax = new Vector2(1f, 1f);
        cRect.pivot = new Vector2(0.5f, 1f);
        cRect.anchoredPosition = Vector2.zero;
        cRect.sizeDelta = Vector2.zero;

        sr.viewport = vpRect;
        sr.content = cRect;
        contentRoot = content.transform;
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

    public void Show(SuspectData suspect)
    {
        if (suspect == null || root == null)
        {
            return;
        }

        if (nameText != null)
        {
            nameText.text = suspect.DisplayName;
        }

        if (bioText != null)
        {
            bioText.text = string.IsNullOrWhiteSpace(suspect.Bio)
                ? "No notes recorded."
                : suspect.Bio;
        }

        if (portraitImage != null)
        {
            portraitImage.sprite = suspect.Portrait;
            portraitImage.color = suspect.Portrait != null
                ? Color.white
                : TrainTheme.PanelInner;
        }

        if (isOpen)
        {
            return;
        }

        root.SetActive(true);
        root.transform.SetAsLastSibling();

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
