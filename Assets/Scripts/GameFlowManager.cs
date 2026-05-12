using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance { get; private set; }

    [Header("Case")]
    [SerializeField] private GameCaseConfig config;

    [Header("End UI")]
    [SerializeField] private GameObject endPanel;
    [SerializeField] private TMP_Text endTitle;
    [SerializeField] private TMP_Text endBody;

    [Header("References")]
    [SerializeField] private PlayerController playerController;

    public GameCaseConfig Config => config;
    public bool IsGameOver { get; private set; }

    private Image endHeaderImage;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        EnsureEndUI();

        playerController = SceneAutoBootstrap.ResolveIfNull(playerController);

        if (endPanel != null)
        {
            endPanel.SetActive(false);
        }

        if (config == null)
        {
            SceneAutoBootstrap.WarnMissingOnce(this, nameof(config), "Assign a GameCaseConfig asset in GameFlowManager.");
        }
    }

    private void EnsureEndUI()
    {
        if (endPanel != null)
        {
            return;
        }

        GameObject canvasGO = new GameObject("EndPanelCanvas",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 70;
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
        panelRect.sizeDelta = new Vector2(960f, 640f);
        panelRect.anchoredPosition = Vector2.zero;
        Image panelImage = panel.GetComponent<Image>();
        panelImage.color = TrainTheme.PanelDark;

        GameObject border = new GameObject("Border", typeof(RectTransform), typeof(Image));
        border.transform.SetParent(panel.transform, false);
        RectTransform borderRect = border.GetComponent<RectTransform>();
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.offsetMin = new Vector2(-5f, -5f);
        borderRect.offsetMax = new Vector2(5f, 5f);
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
        headerRect.sizeDelta = new Vector2(0f, 140f);
        headerRect.anchoredPosition = Vector2.zero;
        endHeaderImage = header.GetComponent<Image>();
        endHeaderImage.color = TrainTheme.WinHeader;
        endHeaderImage.raycastTarget = false;

        endTitle = CreateText(header.transform, "Title", "Verdict", 68f,
            Vector2.zero, Vector2.one, new Vector2(24f, 0f), new Vector2(-24f, 0f),
            TextAlignmentOptions.Center);
        endTitle.color = TrainTheme.TextOnBrass;
        endTitle.fontStyle = FontStyles.Bold;

        GameObject divider = new GameObject("Divider", typeof(RectTransform), typeof(Image));
        divider.transform.SetParent(panel.transform, false);
        RectTransform divRect = divider.GetComponent<RectTransform>();
        divRect.anchorMin = new Vector2(0f, 1f);
        divRect.anchorMax = new Vector2(1f, 1f);
        divRect.pivot = new Vector2(0.5f, 1f);
        divRect.sizeDelta = new Vector2(-220f, 2f);
        divRect.anchoredPosition = new Vector2(0f, -170f);
        Image divImage = divider.GetComponent<Image>();
        divImage.color = TrainTheme.BrassFade;
        divImage.raycastTarget = false;

        endBody = CreateText(panel.transform, "Body",
            "The case has reached its conclusion.", 30f,
            new Vector2(0f, 0f), new Vector2(1f, 1f),
            new Vector2(60f, 100f), new Vector2(-60f, -210f),
            TextAlignmentOptions.Center);
        endBody.color = TrainTheme.TextCream;
        endBody.textWrappingMode = TextWrappingModes.Normal;
        endBody.fontStyle = FontStyles.Italic;

        TextMeshProUGUI footer = CreateText(panel.transform, "Footer",
            "— End of the line —", 20f,
            new Vector2(0f, 0f), new Vector2(1f, 0f),
            new Vector2(20f, 30f), new Vector2(-20f, 70f),
            TextAlignmentOptions.Center);
        footer.color = TrainTheme.TextSubtle;
        footer.fontStyle = FontStyles.Italic;

        endPanel = backdrop;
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

    public string GetAccusationRequirementText()
    {
        if (config == null)
        {
            return "Missing case config.";
        }

        if (ClueInventory.Instance == null)
        {
            return "Missing clue inventory manager.";
        }

        if (ClueInventory.Instance.Count < config.MinimumCluesToAccuse)
        {
            return "Need at least " + config.MinimumCluesToAccuse + " clues before accusing.";
        }

        for (int i = 0; i < config.RequiredKeyClues.Count; i++)
        {
            ClueData keyClue = config.RequiredKeyClues[i];
            if (keyClue != null && !ClueInventory.Instance.HasClue(keyClue))
            {
                return "Missing key clue: " + keyClue.ClueName;
            }
        }

        return "You can accuse now.";
    }

    public void ResolveAccusation(SuspectData selected)
    {
        bool requirementsPassed = GetAccusationRequirementText() == "You can accuse now.";
        bool isCorrect = requirementsPassed
            && selected != null
            && config != null
            && selected.SuspectId == config.MurdererSuspectId;

        ShowEndResult(isCorrect, selected);
    }

    private void ShowEndResult(bool isCorrect, SuspectData selected)
    {
        IsGameOver = true;

        string finalTime = null;
        if (SpeedrunTimerController.Instance != null)
        {
            SpeedrunTimerController.Instance.StopTimer();
            finalTime = SpeedrunTimerController.Instance.FormattedTime;
        }

        if (playerController != null)
        {
            playerController.HaltMovement();
        }

        if (endPanel != null)
        {
            endPanel.SetActive(true);
        }

        if (endHeaderImage != null)
        {
            endHeaderImage.color = isCorrect ? TrainTheme.WinHeader : TrainTheme.LoseHeader;
        }

        if (endTitle != null)
        {
            endTitle.text = isCorrect ? "CASE SOLVED" : "MURDERER ESCAPES";
            endTitle.color = isCorrect ? TrainTheme.TextOnBrass : TrainTheme.TextCream;
        }

        if (endBody != null)
        {
            string body;
            if (isCorrect)
            {
                body = "You correctly identified " + selected.DisplayName + " as the murderer. Case closed.";
            }
            else if (selected != null)
            {
                body = "You accused " + selected.DisplayName + ", but they were innocent. The real murderer escaped.";
            }
            else
            {
                body = "Your accusation failed. The murderer got away.";
            }
            if (!string.IsNullOrEmpty(finalTime))
            {
                body += "\n\n<size=80%>Final Time:</size>  <b>" + finalTime + "</b>";
            }
            endBody.text = body;
        }
    }
}


