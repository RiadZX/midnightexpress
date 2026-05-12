using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ClueJournalItemView : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text titleText;

    public static ClueJournalItemView CreateRuntime(Transform parent)
    {
        GameObject go = new GameObject("ClueItem",
            typeof(RectTransform), typeof(Image), typeof(Button), typeof(ClueJournalItemView));
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(0f, 48f);

        LayoutElement layout = go.AddComponent<LayoutElement>();
        layout.preferredHeight = 48f;
        layout.flexibleWidth = 1f;

        Image bg = go.GetComponent<Image>();
        bg.color = TrainTheme.ItemNormal;

        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = bg;
        ColorBlock cb = btn.colors;
        cb.normalColor = TrainTheme.ItemNormal;
        cb.highlightedColor = TrainTheme.ItemHover;
        cb.pressedColor = TrainTheme.ItemSelected;
        cb.selectedColor = TrainTheme.ItemHover;
        btn.colors = cb;

        GameObject titleGO = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
        titleGO.transform.SetParent(go.transform, false);
        RectTransform tr = titleGO.GetComponent<RectTransform>();
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.offsetMin = new Vector2(14f, 4f);
        tr.offsetMax = new Vector2(-14f, -4f);

        TextMeshProUGUI title = titleGO.GetComponent<TextMeshProUGUI>();
        title.fontSize = 22f;
        title.alignment = TextAlignmentOptions.MidlineLeft;
        title.textWrappingMode = TextWrappingModes.NoWrap;
        title.color = TrainTheme.TextCream;
        if (title.font == null)
        {
            title.font = TMP_Settings.defaultFontAsset;
        }

        ClueJournalItemView view = go.GetComponent<ClueJournalItemView>();
        view.Initialize(btn, title);
        return view;
    }

    private void Initialize(Button button, TMP_Text titleText)
    {
        this.button = button;
        this.titleText = titleText;
    }

    public void Bind(ClueData clue, System.Action onClick)
    {
        if (titleText != null)
        {
            titleText.text = clue != null ? clue.ClueName : "Unknown Clue";
        }

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            if (onClick != null)
            {
                button.onClick.AddListener(() => onClick());
            }
        }
    }
}
