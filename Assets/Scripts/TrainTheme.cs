using UnityEngine;

// 1920s classic-train aesthetic shared across all UIs.
// Deep burgundy/walnut panels, aged-brass accents, parchment text.
public static class TrainTheme
{
    // Panel backgrounds — deep oxblood/walnut tones
    public static readonly Color PanelDark = new Color(0.13f, 0.07f, 0.08f, 1f);
    public static readonly Color PanelLight = new Color(0.18f, 0.10f, 0.11f, 1f);
    public static readonly Color PanelInner = new Color(0.10f, 0.05f, 0.06f, 1f);
    public static readonly Color WoodDark = new Color(0.16f, 0.09f, 0.07f, 1f);

    // Brass / aged-gold accents
    public static readonly Color Brass = new Color(0.74f, 0.58f, 0.28f, 1f);
    public static readonly Color BrassBright = new Color(0.88f, 0.71f, 0.36f, 1f);
    public static readonly Color BrassDark = new Color(0.55f, 0.42f, 0.18f, 1f);
    public static readonly Color BrassFade = new Color(0.74f, 0.58f, 0.28f, 0.5f);

    // Text — parchment / aged paper feel
    public static readonly Color TextCream = new Color(0.93f, 0.87f, 0.75f, 1f);
    public static readonly Color TextParchment = new Color(0.82f, 0.74f, 0.58f, 1f);
    public static readonly Color TextSubtle = new Color(0.62f, 0.55f, 0.45f, 1f);
    public static readonly Color TextOnBrass = new Color(0.13f, 0.07f, 0.08f, 1f);

    // Result states
    public static readonly Color WinHeader = new Color(0.74f, 0.58f, 0.28f, 1f);
    public static readonly Color LoseHeader = new Color(0.55f, 0.15f, 0.20f, 1f);

    // Backdrops
    public static readonly Color Backdrop = new Color(0.04f, 0.02f, 0.03f, 0.85f);
    public static readonly Color BackdropSoft = new Color(0.04f, 0.02f, 0.03f, 0.65f);

    // Selectable item states
    public static readonly Color ItemNormal = new Color(0.16f, 0.09f, 0.07f, 0.85f);
    public static readonly Color ItemHover = new Color(0.22f, 0.13f, 0.10f, 0.95f);
    public static readonly Color ItemSelected = new Color(0.74f, 0.58f, 0.28f, 0.85f);
}
