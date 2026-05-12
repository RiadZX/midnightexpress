using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AccusationSuspectItemView : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private Image portraitImage;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Color normalColor = new Color(0.16f, 0.09f, 0.07f, 0.85f);
    [SerializeField] private Color selectedColor = new Color(0.74f, 0.58f, 0.28f, 0.95f);

    public SuspectData BoundSuspect { get; private set; }

    public static AccusationSuspectItemView CreateRuntime(Transform parent)
    {
        GameObject root = new GameObject("SuspectItem", typeof(RectTransform), typeof(Image), typeof(Button), typeof(AccusationSuspectItemView));
        root.transform.SetParent(parent, false);

        RectTransform rectTransform = root.GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(0f, 72f);
        rectTransform.anchorMin = new Vector2(0f, 1f);
        rectTransform.anchorMax = new Vector2(1f, 1f);
        rectTransform.pivot = new Vector2(0.5f, 1f);

        LayoutElement layoutElement = root.AddComponent<LayoutElement>();
        layoutElement.preferredHeight = 72f;
        layoutElement.flexibleWidth = 1f;

        Image background = root.GetComponent<Image>();
        background.color = new Color(0.16f, 0.09f, 0.07f, 0.85f);

        Button button = root.GetComponent<Button>();
        button.targetGraphic = background;

        GameObject portraitObject = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
        portraitObject.transform.SetParent(root.transform, false);
        RectTransform portraitRect = portraitObject.GetComponent<RectTransform>();
        portraitRect.anchorMin = new Vector2(0f, 0.5f);
        portraitRect.anchorMax = new Vector2(0f, 0.5f);
        portraitRect.pivot = new Vector2(0f, 0.5f);
        portraitRect.anchoredPosition = new Vector2(10f, 0f);
        portraitRect.sizeDelta = new Vector2(52f, 52f);

        GameObject textObject = new GameObject("Name", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(root.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0f, 0f);
        textRect.anchorMax = new Vector2(1f, 1f);
        textRect.offsetMin = new Vector2(72f, 8f);
        textRect.offsetMax = new Vector2(-12f, -8f);

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.fontSize = 26f;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.color = Color.white;
        if (text.font == null)
        {
            text.font = TMP_Settings.defaultFontAsset;
        }

        AccusationSuspectItemView view = root.GetComponent<AccusationSuspectItemView>();
        view.Initialize(button, text, portraitObject.GetComponent<Image>(), background);
        return view;
    }

    private void Initialize(Button button, TMP_Text nameText, Image portraitImage, Image backgroundImage)
    {
        this.button = button;
        this.nameText = nameText;
        this.portraitImage = portraitImage;
        this.backgroundImage = backgroundImage;
        if (backgroundImage != null)
        {
            backgroundImage.color = normalColor;
        }
    }

    public void SetSelected(bool selected)
    {
        if (backgroundImage != null)
        {
            backgroundImage.color = selected ? selectedColor : normalColor;
        }
    }

    public void Bind(SuspectData suspect, System.Action onSelected)
    {
        BoundSuspect = suspect;

        if (nameText != null)
        {
            nameText.text = suspect != null ? suspect.DisplayName : "Unknown";
        }

        if (portraitImage != null)
        {
            portraitImage.sprite = suspect != null ? suspect.Portrait : null;
            portraitImage.enabled = suspect != null && suspect.Portrait != null;
        }

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            if (onSelected != null)
            {
                button.onClick.AddListener(() => onSelected());
            }
        }
    }
}

