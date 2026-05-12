using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AccusationUI : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject root;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private TMP_Text statusText;

    [Header("Suspects")]
    [SerializeField] private Transform suspectListParent;
    [SerializeField] private AccusationSuspectItemView suspectItemPrefab;

    [Header("References")]
    [SerializeField] private PlayerController playerController;

    private readonly List<AccusationSuspectItemView> activeItems = new List<AccusationSuspectItemView>();
    private SuspectData selectedSuspect;
    private bool isOpen;

    public static AccusationUI EnsureInScene()
    {
        AccusationUI existing = SceneAutoBootstrap.ResolveIfNull<AccusationUI>(null);
        if (existing != null)
        {
            return existing;
        }

        GameObject go = new GameObject("AccusationUI", typeof(AccusationUI));
        return go.GetComponent<AccusationUI>();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BootstrapOnSceneLoad()
    {
        EnsureInScene();
    }

    private void Awake()
    {
        EnsureUI();

        playerController = SceneAutoBootstrap.ResolveIfNull(playerController);

        if (root == null)
        {
            root = gameObject;
        }

        if (suspectListParent == null)
        {
            suspectListParent = transform.Find("SuspectListRoot");
            if (suspectListParent == null && root != null)
            {
                suspectListParent = root.transform.Find("SuspectListRoot");
            }
        }

        if (confirmButton != null)
        {
            confirmButton.onClick.AddListener(ConfirmSelection);
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(Close);
        }

        if (root != null)
        {
            root.SetActive(false);
        }

        EnsureListParentIsVisible();
    }

    private void EnsureUI()
    {
        if (root != null)
        {
            return;
        }

        GameObject canvasGO = new GameObject("AccusationCanvas",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 55;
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
        panelRect.sizeDelta = new Vector2(1140f, 860f);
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

        GameObject header = new GameObject("Header", typeof(RectTransform), typeof(Image));
        header.transform.SetParent(panel.transform, false);
        RectTransform headerRect = header.GetComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0f, 1f);
        headerRect.anchorMax = new Vector2(1f, 1f);
        headerRect.pivot = new Vector2(0.5f, 1f);
        headerRect.sizeDelta = new Vector2(0f, 90f);
        headerRect.anchoredPosition = Vector2.zero;
        Image headerImage = header.GetComponent<Image>();
        headerImage.color = TrainTheme.Brass;
        headerImage.raycastTarget = false;

        TextMeshProUGUI headerText = CreateText(header.transform, "HeaderText", "PRESENT YOUR VERDICT", 38f,
            Vector2.zero, Vector2.one, new Vector2(24f, 0f), new Vector2(-24f, 0f),
            TextAlignmentOptions.Center);
        headerText.color = TrainTheme.TextOnBrass;
        headerText.fontStyle = FontStyles.Bold;

        TextMeshProUGUI subtitle = CreateText(panel.transform, "Subtitle",
            "Name the passenger responsible for the crime.", 22f,
            new Vector2(0f, 1f), new Vector2(1f, 1f),
            new Vector2(40f, -140f), new Vector2(-40f, -100f),
            TextAlignmentOptions.Center);
        subtitle.color = TrainTheme.TextParchment;
        subtitle.fontStyle = FontStyles.Italic;

        statusText = CreateText(panel.transform, "Status", "", 22f,
            new Vector2(0f, 0f), new Vector2(1f, 0f),
            new Vector2(40f, 120f), new Vector2(-40f, 160f),
            TextAlignmentOptions.Center);
        statusText.color = TrainTheme.TextCream;
        statusText.fontStyle = FontStyles.Italic;

        // Scroll-able suspect list in the middle
        GameObject listFrame = new GameObject("ListFrame", typeof(RectTransform), typeof(Image));
        listFrame.transform.SetParent(panel.transform, false);
        RectTransform listFrameRect = listFrame.GetComponent<RectTransform>();
        listFrameRect.anchorMin = new Vector2(0f, 0f);
        listFrameRect.anchorMax = new Vector2(1f, 1f);
        listFrameRect.offsetMin = new Vector2(40f, 175f);
        listFrameRect.offsetMax = new Vector2(-40f, -160f);
        Image listFrameImage = listFrame.GetComponent<Image>();
        listFrameImage.color = TrainTheme.PanelInner;

        Transform scrollContent;
        BuildScrollView(listFrame.transform, "SuspectScroll", out scrollContent);
        suspectListParent = scrollContent;

        // Buttons: cancel (left), confirm (right) at the bottom
        confirmButton = CreateButton(panel.transform, "ConfirmButton", "Confirm Accusation",
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
            new Vector2(-300f, 30f), new Vector2(300f, 80f),
            TrainTheme.Brass, TrainTheme.BrassBright, TrainTheme.TextOnBrass, true);

        closeButton = CreateButton(panel.transform, "CloseButton", "Withdraw",
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0.5f, 0f),
            new Vector2(40f, 30f), new Vector2(240f, 80f),
            TrainTheme.WoodDark, TrainTheme.PanelLight, TrainTheme.TextCream, false);

        root = backdrop;
    }

    private Button CreateButton(Transform parent, string name, string label,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 offsetMin, Vector2 offsetMax,
        Color normal, Color highlight, Color textColor, bool bold)
    {
        GameObject buttonGO = new GameObject(name,
            typeof(RectTransform), typeof(Image), typeof(Button));
        buttonGO.transform.SetParent(parent, false);
        RectTransform rect = buttonGO.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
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

        TextMeshProUGUI lbl = CreateText(buttonGO.transform, "Label", label, 24f,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            TextAlignmentOptions.Center);
        lbl.color = textColor;
        if (bold)
        {
            lbl.fontStyle = FontStyles.Bold;
        }
        return btn;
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

        VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 8f;
        vlg.padding = new RectOffset(12, 12, 12, 12);
        vlg.childAlignment = TextAnchor.UpperCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
        csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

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

    public void Open()
    {
        if (root == null || GameFlowManager.Instance == null)
        {
            if (root == null)
            {
                SceneAutoBootstrap.WarnMissingOnce(this, nameof(root), "Accusation panel cannot open without root.");
            }

            if (GameFlowManager.Instance == null)
            {
                SceneAutoBootstrap.WarnMissingOnce(this, "GameFlowManager.Instance", "Add one GameFlowManager to the scene.");
            }
            return;
        }

        if (isOpen)
        {
            BuildSuspectList();
            SetStatus(GameFlowManager.Instance.GetAccusationRequirementText());
            return;
        }

        root.SetActive(true);
        if (playerController != null)
        {
            playerController.HaltMovement();
        }

        isOpen = true;
        BuildSuspectList();
        SetStatus(GameFlowManager.Instance.GetAccusationRequirementText());
    }

    public void Close()
    {
        if (root != null)
        {
            root.SetActive(false);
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

    private void BuildSuspectList()
    {
        bool fallbackToRoot = false;
        if (suspectListParent == null && root != null)
        {
            suspectListParent = root.transform;
            fallbackToRoot = true;
            EnsureListParentIsVisible();
        }

        foreach (AccusationSuspectItemView item in activeItems)
        {
            if (item != null)
            {
                Destroy(item.gameObject);
            }
        }
        activeItems.Clear();
        selectedSuspect = null;

        if (suspectListParent != null && !fallbackToRoot)
        {
            for (int i = suspectListParent.childCount - 1; i >= 0; i--)
            {
                Destroy(suspectListParent.GetChild(i).gameObject);
            }
        }

        IReadOnlyList<SuspectData> suspects = GameFlowManager.Instance.Config != null
            ? GameFlowManager.Instance.Config.Suspects
            : null;

        if (suspects == null || suspectListParent == null)
        {
            if (suspects == null)
            {
                SceneAutoBootstrap.WarnMissingOnce(this, "Config.Suspects", "Assign GameCaseConfig with suspects in GameFlowManager.");
            }

            if (suspectListParent == null)
            {
                SceneAutoBootstrap.WarnMissingOnce(this, nameof(suspectListParent), "Assign a suspect list parent transform.");
            }
            return;
        }

        if (suspects.Count == 0)
        {
            SetStatus("No suspects configured in the case asset.");
            return;
        }

        if (suspectItemPrefab == null)
        {
            SceneAutoBootstrap.WarnMissingOnce(this, nameof(suspectItemPrefab), "Missing suspect prefab, generating fallback list items at runtime.");
        }

        for (int i = 0; i < suspects.Count; i++)
        {
            SuspectData suspect = suspects[i];
            AccusationSuspectItemView item = suspectItemPrefab != null
                ? Instantiate(suspectItemPrefab, suspectListParent)
                : AccusationSuspectItemView.CreateRuntime(suspectListParent);
            activeItems.Add(item);
            item.Bind(suspect, () => SelectSuspect(suspect));
        }
    }

    private void EnsureListParentIsVisible()
    {
        if (suspectListParent == null)
        {
            return;
        }

        RectTransform rectTransform = suspectListParent as RectTransform;
        if (rectTransform == null)
        {
            SceneAutoBootstrap.WarnMissingOnce(this, nameof(suspectListParent), "Suspect list parent must be a UI RectTransform under the accusation panel.");
            return;
        }

        VerticalLayoutGroup layoutGroup = suspectListParent.GetComponent<VerticalLayoutGroup>();
        if (layoutGroup == null)
        {
            layoutGroup = suspectListParent.gameObject.AddComponent<VerticalLayoutGroup>();
        }

        layoutGroup.childAlignment = TextAnchor.UpperCenter;
        layoutGroup.spacing = 8f;
        layoutGroup.childControlWidth = true;
        layoutGroup.childControlHeight = true;
        layoutGroup.childForceExpandWidth = true;
        layoutGroup.childForceExpandHeight = false;

        ContentSizeFitter fitter = suspectListParent.GetComponent<ContentSizeFitter>();
        if (fitter == null)
        {
            fitter = suspectListParent.gameObject.AddComponent<ContentSizeFitter>();
        }

        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    }

    private void SelectSuspect(SuspectData suspect)
    {
        selectedSuspect = suspect;

        foreach (AccusationSuspectItemView item in activeItems)
        {
            if (item == null)
            {
                continue;
            }
            item.SetSelected(item.BoundSuspect == suspect);
        }

        SetStatus("Selected: " + (suspect != null ? suspect.DisplayName : "None"));
    }

    private void ConfirmSelection()
    {
        if (selectedSuspect == null || GameFlowManager.Instance == null)
        {
            SetStatus("Pick a suspect first.");
            return;
        }

        GameFlowManager.Instance.ResolveAccusation(selectedSuspect);

        // Game-over halts the player; just hide the panel without restoring movement.
        if (GameFlowManager.Instance.IsGameOver)
        {
            if (root != null)
            {
                root.SetActive(false);
            }
        }
        else
        {
            Close();
        }
    }

    private void SetStatus(string text)
    {
        if (statusText != null)
        {
            statusText.text = text;
        }
    }
}


