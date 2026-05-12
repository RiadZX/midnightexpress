using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class ClueJournalUI : MonoBehaviour
{
    [Header("Open/Close")]
    [SerializeField] private KeyCode toggleKey = KeyCode.Tab;
    [SerializeField] private GameObject root;

    [Header("List")]
    [SerializeField] private Transform listParent;
    [SerializeField] private ClueJournalItemView listItemPrefab;

    [Header("Details")]
    [SerializeField] private Image detailImage;
    [SerializeField] private TMP_Text detailTitle;
    [SerializeField] private TMP_Text detailDescription;
    [SerializeField] private TMP_Text countText;

    [Header("References")]
    [SerializeField] private PlayerController playerController;

    private readonly List<ClueJournalItemView> activeItems = new List<ClueJournalItemView>();

    public static ClueJournalUI EnsureInScene()
    {
        ClueJournalUI existing = SceneAutoBootstrap.ResolveIfNull<ClueJournalUI>(null);
        if (existing != null)
        {
            return existing;
        }

        GameObject go = new GameObject("ClueJournalUI", typeof(ClueJournalUI));
        return go.GetComponent<ClueJournalUI>();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BootstrapOnSceneLoad()
    {
        EnsureInScene();
    }

    private void Awake()
    {
        EnsureUI();
    }

    private void Start()
    {
        playerController = SceneAutoBootstrap.ResolveIfNull(playerController);

        if (root != null)
        {
            root.SetActive(false);
        }

        if (ClueInventory.Instance != null)
        {
            ClueInventory.Instance.OnInventoryChanged += Refresh;
        }
    }

    private void OnDestroy()
    {
        if (ClueInventory.Instance != null)
        {
            ClueInventory.Instance.OnInventoryChanged -= Refresh;
        }
    }

    private void Update()
    {
        if (WasTogglePressed())
        {
            Toggle();
        }
    }

    private bool WasTogglePressed()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            return true;
        }
#if ENABLE_INPUT_SYSTEM
        Gamepad pad = Gamepad.current;
        if (pad != null && (pad.selectButton.wasPressedThisFrame || pad.startButton.wasPressedThisFrame))
        {
            return true;
        }
#endif
        return false;
    }

    public void Toggle()
    {
        if (root == null)
        {
            return;
        }

        bool willOpen = !root.activeSelf;
        root.SetActive(willOpen);

        if (willOpen)
        {
            Refresh();
            if (playerController != null)
            {
                playerController.HaltMovement();
            }
        }
        else if (playerController != null)
        {
            playerController.RestoreMovement();
        }
    }

    public void Close()
    {
        if (root != null)
        {
            root.SetActive(false);
        }

        if (playerController != null)
        {
            playerController.RestoreMovement();
        }
    }

    private void EnsureUI()
    {
        if (root != null)
        {
            return;
        }

        GameObject canvasGO = new GameObject("ClueJournalCanvas",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 40;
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
        backdropImage.color = TrainTheme.BackdropSoft;
        backdropImage.raycastTarget = true;

        GameObject panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(backdrop.transform, false);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = new Vector2(60f, 60f);
        panelRect.offsetMax = new Vector2(-60f, -60f);
        Image panelImage = panel.GetComponent<Image>();
        panelImage.color = TrainTheme.PanelDark;

        GameObject panelBorder = new GameObject("Border", typeof(RectTransform), typeof(Image));
        panelBorder.transform.SetParent(panel.transform, false);
        RectTransform pbRect = panelBorder.GetComponent<RectTransform>();
        pbRect.anchorMin = Vector2.zero;
        pbRect.anchorMax = Vector2.one;
        pbRect.offsetMin = new Vector2(-4f, -4f);
        pbRect.offsetMax = new Vector2(4f, 4f);
        panelBorder.transform.SetAsFirstSibling();
        Image pbImage = panelBorder.GetComponent<Image>();
        pbImage.color = TrainTheme.Brass;
        pbImage.raycastTarget = false;

        const float headerHeight = 110f;
        const float footerHeight = 50f;
        const float listWidth = 420f;
        const float gutter = 30f;
        const float imageHeight = 360f;
        const float titleHeight = 56f;
        const float descGap = 18f;
        const float pad = 30f;

        // Title bar across the top
        GameObject titleBar = new GameObject("TitleBar", typeof(RectTransform), typeof(Image));
        titleBar.transform.SetParent(panel.transform, false);
        RectTransform tbRect = titleBar.GetComponent<RectTransform>();
        tbRect.anchorMin = new Vector2(0f, 1f);
        tbRect.anchorMax = new Vector2(1f, 1f);
        tbRect.pivot = new Vector2(0.5f, 1f);
        tbRect.sizeDelta = new Vector2(0f, 90f);
        tbRect.anchoredPosition = Vector2.zero;
        Image tbImage = titleBar.GetComponent<Image>();
        tbImage.color = TrainTheme.Brass;
        tbImage.raycastTarget = false;

        TextMeshProUGUI titleText = CreateText(titleBar.transform, "Title", "DETECTIVE'S JOURNAL", 44f,
            Vector2.zero, Vector2.one, new Vector2(pad, 0f), new Vector2(-pad, 0f),
            TextAlignmentOptions.Center);
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = TrainTheme.TextOnBrass;

        countText = CreateText(panel.transform, "Count", "Clues Found: 0", 24f,
            new Vector2(0f, 1f), new Vector2(1f, 1f),
            new Vector2(pad, -(headerHeight + 8f)), new Vector2(-pad, -90f),
            TextAlignmentOptions.TopLeft);
        countText.color = TrainTheme.TextParchment;
        countText.fontStyle = FontStyles.Italic;

        TextMeshProUGUI closeHint = CreateText(panel.transform, "CloseHint", "Press [Tab] to close", 20f,
            new Vector2(1f, 0f), new Vector2(1f, 0f),
            new Vector2(-280f, 14f), new Vector2(-pad, footerHeight - 6f),
            TextAlignmentOptions.BottomRight);
        closeHint.color = TrainTheme.TextSubtle;
        closeHint.fontStyle = FontStyles.Italic;

        // List column with ScrollRect
        GameObject listColumn = new GameObject("ListColumn", typeof(RectTransform), typeof(Image));
        listColumn.transform.SetParent(panel.transform, false);
        RectTransform listColRect = listColumn.GetComponent<RectTransform>();
        listColRect.anchorMin = new Vector2(0f, 0f);
        listColRect.anchorMax = new Vector2(0f, 1f);
        listColRect.pivot = new Vector2(0f, 0.5f);
        listColRect.anchoredPosition = new Vector2(pad, 0f);
        listColRect.sizeDelta = new Vector2(listWidth, -(headerHeight + footerHeight));
        Image listBg = listColumn.GetComponent<Image>();
        listBg.color = TrainTheme.PanelInner;

        Transform listContentRoot;
        BuildScrollView(listColumn.transform, "ListScroll", out listContentRoot, addLayoutGroup: true);
        listParent = listContentRoot;

        // Detail column
        GameObject detailColumn = new GameObject("DetailColumn", typeof(RectTransform));
        detailColumn.transform.SetParent(panel.transform, false);
        RectTransform detailColRect = detailColumn.GetComponent<RectTransform>();
        detailColRect.anchorMin = new Vector2(0f, 0f);
        detailColRect.anchorMax = new Vector2(1f, 1f);
        detailColRect.offsetMin = new Vector2(pad + listWidth + gutter, footerHeight);
        detailColRect.offsetMax = new Vector2(-pad, -headerHeight);

        // Image at top of detail column
        GameObject imageGO = new GameObject("DetailImage", typeof(RectTransform), typeof(Image));
        imageGO.transform.SetParent(detailColumn.transform, false);
        RectTransform imageRect = imageGO.GetComponent<RectTransform>();
        imageRect.anchorMin = new Vector2(0f, 1f);
        imageRect.anchorMax = new Vector2(1f, 1f);
        imageRect.pivot = new Vector2(0.5f, 1f);
        imageRect.sizeDelta = new Vector2(0f, imageHeight);
        imageRect.anchoredPosition = Vector2.zero;
        detailImage = imageGO.GetComponent<Image>();
        detailImage.color = Color.white;
        detailImage.preserveAspect = true;
        detailImage.enabled = false;

        // Title under image
        detailTitle = CreateText(detailColumn.transform, "DetailTitle", "No Clue Selected", 38f,
            new Vector2(0f, 1f), new Vector2(1f, 1f),
            new Vector2(0f, -(imageHeight + titleHeight + 12f)), new Vector2(0f, -(imageHeight + 12f)),
            TextAlignmentOptions.TopLeft);
        detailTitle.fontStyle = FontStyles.Bold;
        detailTitle.color = TrainTheme.TextCream;

        // Scrollable description below title
        GameObject descScrollHolder = new GameObject("DescriptionFrame", typeof(RectTransform), typeof(Image));
        descScrollHolder.transform.SetParent(detailColumn.transform, false);
        RectTransform descRect = descScrollHolder.GetComponent<RectTransform>();
        descRect.anchorMin = new Vector2(0f, 0f);
        descRect.anchorMax = new Vector2(1f, 1f);
        descRect.offsetMin = new Vector2(0f, 0f);
        descRect.offsetMax = new Vector2(0f, -(imageHeight + titleHeight + descGap + 12f));
        Image descFrameBg = descScrollHolder.GetComponent<Image>();
        descFrameBg.color = TrainTheme.PanelInner;

        Transform descContentRoot;
        ScrollRect descScroll = BuildScrollView(descScrollHolder.transform, "DescScroll", out descContentRoot, addLayoutGroup: false);

        // The description text IS the content (auto-grows vertically)
        GameObject descTextGO = new GameObject("DescriptionText", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(ContentSizeFitter));
        descTextGO.transform.SetParent(descContentRoot, false);
        RectTransform descTextRect = descTextGO.GetComponent<RectTransform>();
        descTextRect.anchorMin = new Vector2(0f, 1f);
        descTextRect.anchorMax = new Vector2(1f, 1f);
        descTextRect.pivot = new Vector2(0.5f, 1f);
        descTextRect.anchoredPosition = Vector2.zero;
        descTextRect.sizeDelta = new Vector2(-24f, 0f);
        detailDescription = descTextGO.GetComponent<TextMeshProUGUI>();
        detailDescription.fontSize = 24f;
        detailDescription.alignment = TextAlignmentOptions.TopLeft;
        detailDescription.color = TrainTheme.TextParchment;
        detailDescription.textWrappingMode = TextWrappingModes.Normal;
        detailDescription.text = "Collect clues throughout the train to study them here.";
        detailDescription.raycastTarget = false;
        if (detailDescription.font == null)
        {
            detailDescription.font = TMP_Settings.defaultFontAsset;
        }
        ContentSizeFitter descCsf = descTextGO.GetComponent<ContentSizeFitter>();
        descCsf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        descCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Wire descScroll's content reference to the text's RectTransform
        RectTransform descContentRect = descContentRoot as RectTransform;
        if (descContentRect != null)
        {
            descContentRect.anchorMin = new Vector2(0f, 1f);
            descContentRect.anchorMax = new Vector2(1f, 1f);
            descContentRect.pivot = new Vector2(0.5f, 1f);
            descContentRect.anchoredPosition = Vector2.zero;
            ContentSizeFitter contentCsf = descContentRoot.gameObject.AddComponent<ContentSizeFitter>();
            contentCsf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            contentCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            VerticalLayoutGroup contentVlg = descContentRoot.gameObject.AddComponent<VerticalLayoutGroup>();
            contentVlg.padding = new RectOffset(12, 12, 12, 12);
            contentVlg.childAlignment = TextAnchor.UpperLeft;
            contentVlg.childControlWidth = true;
            contentVlg.childControlHeight = true;
            contentVlg.childForceExpandWidth = true;
            contentVlg.childForceExpandHeight = false;
        }

        root = backdrop;
        root.SetActive(false);
    }

    private ScrollRect BuildScrollView(Transform parent, string name, out Transform contentRoot, bool addLayoutGroup)
    {
        GameObject scroll = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(ScrollRect));
        scroll.transform.SetParent(parent, false);
        RectTransform scrollRect = scroll.GetComponent<RectTransform>();
        scrollRect.anchorMin = Vector2.zero;
        scrollRect.anchorMax = Vector2.one;
        scrollRect.offsetMin = Vector2.zero;
        scrollRect.offsetMax = Vector2.zero;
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
        cRect.sizeDelta = new Vector2(0f, 0f);

        if (addLayoutGroup)
        {
            VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 6f;
            vlg.padding = new RectOffset(10, 10, 10, 10);
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        sr.viewport = vpRect;
        sr.content = cRect;
        contentRoot = content.transform;
        return sr;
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

    private void Refresh()
    {
        if (ClueInventory.Instance == null || listParent == null)
        {
            if (ClueInventory.Instance == null)
            {
                SceneAutoBootstrap.WarnMissingOnce(this, "ClueInventory.Instance", "Journal cannot populate clues without ClueInventory.");
            }

            if (listParent == null)
            {
                SceneAutoBootstrap.WarnMissingOnce(this, nameof(listParent), "Assign a content parent for journal list items.");
            }
            return;
        }

        foreach (ClueJournalItemView item in activeItems)
        {
            if (item != null)
            {
                Destroy(item.gameObject);
            }
        }
        activeItems.Clear();

        IReadOnlyList<ClueData> clues = ClueInventory.Instance.FoundClues;

        if (countText != null)
        {
            countText.text = "Clues Found: " + clues.Count;
        }

        for (int i = 0; i < clues.Count; i++)
        {
            ClueData clue = clues[i];
            ClueJournalItemView item = listItemPrefab != null
                ? Instantiate(listItemPrefab, listParent)
                : ClueJournalItemView.CreateRuntime(listParent);
            activeItems.Add(item);
            item.Bind(clue, () => ShowDetails(clue));
        }

        if (clues.Count > 0)
        {
            ShowDetails(clues[0]);
        }
        else
        {
            ShowDetails(null);
        }
    }

    private void ShowDetails(ClueData clue)
    {
        if (detailTitle != null)
        {
            detailTitle.text = clue != null ? clue.ClueName : "No Clue Selected";
        }

        if (detailDescription != null)
        {
            detailDescription.text = clue != null ? clue.Description : "Collect clues in train carts to analyze them here.";
        }

        if (detailImage != null)
        {
            Sprite shown = clue != null ? clue.PopupImage : null;
            detailImage.sprite = shown;
            detailImage.enabled = shown != null;
        }
    }
}
