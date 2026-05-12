using System.Collections.Generic;
using UnityEngine;

// Auto-attached backdrop that simulates scenery rushing past the train windows.
// Renders a sepia background fill plus animated speed-bands at varied Y positions.
public class TrainBackdropController : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] private Color backgroundColor = new Color(0.08f, 0.05f, 0.06f, 1f);

    [Header("Speed Bands")]
    [SerializeField] private int bandCount = 18;
    [SerializeField] private float bandMinSpeed = 6f;
    [SerializeField] private float bandMaxSpeed = 28f;
    [SerializeField] private float bandMinHeight = 0.08f;
    [SerializeField] private float bandMaxHeight = 0.32f;
    [SerializeField] private float bandMinWidth = 1.0f;
    [SerializeField] private float bandMaxWidth = 4.5f;
    [Tooltip("Chance (0-1) that a band is a bright 'passing light' instead of a dim sepia streak.")]
    [SerializeField, Range(0f, 1f)] private float bandLightChance = 0.30f;
    [Tooltip("Bands only appear in the top and bottom 'window strips' (this fraction of view height from each edge).")]
    [SerializeField, Range(0.05f, 0.5f)] private float bandWindowStripFraction = 0.18f;

    [Header("Telephone Poles / Passing Lights")]
    [SerializeField] private int poleCount = 8;
    [SerializeField] private float poleSpeed = 32f;
    [SerializeField] private float poleMinSpawnInterval = 0.5f;
    [SerializeField] private float poleMaxSpawnInterval = 1.8f;
    [SerializeField] private float poleWidth = 0.22f;
    [SerializeField] private Color poleColor = new Color(0.92f, 0.78f, 0.38f, 0.95f);
    [SerializeField] private Color poleDarkColor = new Color(0.05f, 0.03f, 0.02f, 0.95f);
    [Tooltip("Half the poles are bright lamp lights, the other half are dark silhouettes.")]
    [SerializeField, Range(0f, 1f)] private float poleLightChance = 0.5f;

    [Header("Window Frame")]
    [SerializeField] private bool showWindowFrame = true;
    [Tooltip("Total thickness of the wooden frame bar at the top and bottom of the screen.")]
    [SerializeField] private float frameThicknessTopBottom = 0.30f;
    [Tooltip("Thickness of the brass trim strip along the inner edge of each frame.")]
    [SerializeField] private float frameTrimThickness = 0.12f;
    [SerializeField] private Color frameColor = new Color(0.18f, 0.10f, 0.06f, 1f);
    [SerializeField] private Color frameTrimColor = new Color(0.92f, 0.74f, 0.32f, 1f);
    [SerializeField] private int frameSortingOrder = 1000;

    [Header("Sorting")]
    [SerializeField] private int sortingOrder = -100;

    private Camera cam;
    private Transform backdropRoot;
    private Sprite squareSprite;
    private readonly List<Band> bands = new List<Band>();
    private readonly List<Pole> poles = new List<Pole>();
    private float nextPoleSpawnTime;
    private int nextPoleIndex;

    private struct Band
    {
        public Transform t;
        public float speed;
        public float width;
    }

    private struct Pole
    {
        public Transform t;
        public bool active;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (Object.FindFirstObjectByType<TrainBackdropController>(FindObjectsInactive.Include) != null)
        {
            return;
        }
        Camera cam = Camera.main;
        if (cam == null)
        {
            return;
        }
        cam.gameObject.AddComponent<TrainBackdropController>();
    }

    private void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            cam = Camera.main;
        }
        if (cam == null)
        {
            return;
        }

        squareSprite = CreateSquareSprite();
        BuildBackdrop();
    }

    private static Sprite CreateSquareSprite()
    {
        Texture2D tex = Texture2D.whiteTexture;
        return Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 1f);
    }

    private void BuildBackdrop()
    {
        backdropRoot = new GameObject("TrainBackdrop").transform;
        backdropRoot.SetParent(transform, false);

        float viewH = cam.orthographicSize * 2f;
        float viewW = viewH * cam.aspect;

        // Solid background fill — slightly oversized to handle aspect changes.
        GameObject bg = new GameObject("Background", typeof(SpriteRenderer));
        bg.transform.SetParent(backdropRoot, false);
        bg.transform.localPosition = new Vector3(0f, 0f, 5f);
        bg.transform.localScale = new Vector3(viewW * 1.5f, viewH * 1.5f, 1f);
        SpriteRenderer bgSr = bg.GetComponent<SpriteRenderer>();
        bgSr.sprite = squareSprite;
        bgSr.color = backgroundColor;
        bgSr.sortingOrder = sortingOrder;

        // Speed bands scrolling left — confined to the top and bottom "window strips"
        // so they don't overlap the gameplay area and look chaotic.
        for (int i = 0; i < bandCount; i++)
        {
            GameObject b = new GameObject("Band_" + i, typeof(SpriteRenderer));
            b.transform.SetParent(backdropRoot, false);

            float bandHeight = Random.Range(bandMinHeight, bandMaxHeight);
            float bandWidth = Random.Range(bandMinWidth, bandMaxWidth);
            float yPos = RandomBandY(viewH);
            float xPos = Random.Range(-viewW * 0.7f, viewW * 0.7f);

            b.transform.localPosition = new Vector3(xPos, yPos, 4.5f);
            b.transform.localScale = new Vector3(bandWidth, bandHeight, 1f);

            SpriteRenderer sr = b.GetComponent<SpriteRenderer>();
            sr.sprite = squareSprite;

            // Some bands are bright "passing window lights" — warm white/yellow,
            // the rest are dim sepia streaks for layered motion-blur depth.
            if (Random.value < bandLightChance)
            {
                float w = Random.Range(0.92f, 1.0f);
                sr.color = new Color(w, w * 0.92f, w * 0.55f, Random.Range(0.85f, 1.0f));
            }
            else
            {
                float v = Random.Range(0.45f, 0.85f);
                float a = Random.Range(0.40f, 0.75f);
                sr.color = new Color(v * 0.78f, v * 0.58f, v * 0.28f, a);
            }
            sr.sortingOrder = sortingOrder + 1;

            bands.Add(new Band { t = b.transform, speed = Random.Range(bandMinSpeed, bandMaxSpeed), width = bandWidth });
        }

        // Pre-create the telephone-pole pool, all initially disabled offscreen.
        // Half the poles are dark silhouettes, half are bright lamp lights.
        for (int i = 0; i < poleCount; i++)
        {
            GameObject p = new GameObject("Pole_" + i, typeof(SpriteRenderer));
            p.transform.SetParent(backdropRoot, false);
            p.transform.localPosition = new Vector3(viewW * 2f, 0f, 4.4f);
            p.transform.localScale = new Vector3(poleWidth, viewH * 1.2f, 1f);
            SpriteRenderer psr = p.GetComponent<SpriteRenderer>();
            psr.sprite = squareSprite;
            psr.color = Random.value < poleLightChance ? poleColor : poleDarkColor;
            psr.sortingOrder = sortingOrder + 2;
            p.SetActive(false);
            poles.Add(new Pole { t = p.transform, active = false });
        }
        nextPoleSpawnTime = Time.time + Random.Range(poleMinSpawnInterval, poleMaxSpawnInterval);

        if (showWindowFrame)
        {
            BuildWindowFrame(viewH, viewW);
        }
    }

    private void BuildWindowFrame(float viewH, float viewW)
    {
        // Top and bottom dark walnut bars with brass trim, framing the gameplay area.
        BuildFrameBar("Frame_Top", new Vector2(0.5f, 1f), new Vector3(0f, viewH * 0.5f, 3f), viewW * 1.5f,
            frameThicknessTopBottom, frameColor, frameTrimColor, trimOnBottom: true);
        BuildFrameBar("Frame_Bottom", new Vector2(0.5f, 0f), new Vector3(0f, -viewH * 0.5f, 3f), viewW * 1.5f,
            frameThicknessTopBottom, frameColor, frameTrimColor, trimOnBottom: false);
    }

    private void BuildFrameBar(string name, Vector2 pivot, Vector3 worldPos, float width, float thickness,
        Color body, Color trim, bool trimOnBottom)
    {
        // Body bar — centered so its outer edge sits exactly at the screen edge.
        GameObject bar = new GameObject(name, typeof(SpriteRenderer));
        bar.transform.SetParent(backdropRoot, false);
        Vector3 bodyPos = worldPos;
        bodyPos.y += pivot.y < 0.5f ? thickness * 0.5f : -thickness * 0.5f;
        bar.transform.localPosition = bodyPos;
        bar.transform.localScale = new Vector3(width, thickness, 1f);
        SpriteRenderer barSr = bar.GetComponent<SpriteRenderer>();
        barSr.sprite = squareSprite;
        barSr.color = body;
        barSr.sortingOrder = frameSortingOrder;

        // Brass trim — sibling of the bar (so it has its own absolute scale)
        // and positioned INSIDE the bar's inner edge so the higher sortingOrder
        // paints it directly over the walnut, guaranteeing visibility.
        float clampedTrim = Mathf.Min(frameTrimThickness, thickness * 0.6f);
        GameObject strip = new GameObject(name + "_Trim", typeof(SpriteRenderer));
        strip.transform.SetParent(backdropRoot, false);
        Vector3 trimPos = bodyPos;
        if (pivot.y > 0.5f)
        {
            // Top bar — trim sits at the inner (lower) edge, on top of the body.
            trimPos.y = bodyPos.y - thickness * 0.5f + clampedTrim * 0.5f;
        }
        else
        {
            // Bottom bar — trim sits at the inner (upper) edge, on top of the body.
            trimPos.y = bodyPos.y + thickness * 0.5f - clampedTrim * 0.5f;
        }
        trimPos.z = bodyPos.z - 0.05f;
        strip.transform.localPosition = trimPos;
        strip.transform.localScale = new Vector3(width, clampedTrim, 1f);
        SpriteRenderer stripSr = strip.GetComponent<SpriteRenderer>();
        stripSr.sprite = squareSprite;
        stripSr.color = trim;
        stripSr.sortingOrder = frameSortingOrder + 1;
    }

    private void Update()
    {
        if (cam == null || bands.Count == 0)
        {
            return;
        }

        float viewH = cam.orthographicSize * 2f;
        float viewW = viewH * cam.aspect;
        float recycleX = viewW * 0.7f;
        float recycleEdge = -recycleX;

        // Speed bands
        for (int i = 0; i < bands.Count; i++)
        {
            Band band = bands[i];
            Vector3 p = band.t.localPosition;
            p.x -= band.speed * Time.deltaTime;

            if (p.x + band.width * 0.5f < recycleEdge)
            {
                p.x = recycleX;
                p.y = RandomBandY(viewH);
            }

            band.t.localPosition = p;
        }

        // Telephone poles — spawn at intervals, active poles scroll left fast, deactivate offscreen.
        if (Time.time >= nextPoleSpawnTime)
        {
            TrySpawnPole(viewW);
            nextPoleSpawnTime = Time.time + Random.Range(poleMinSpawnInterval, poleMaxSpawnInterval);
        }

        for (int i = 0; i < poles.Count; i++)
        {
            Pole pole = poles[i];
            if (!pole.active)
            {
                continue;
            }
            Vector3 p = pole.t.localPosition;
            p.x -= poleSpeed * Time.deltaTime;
            if (p.x < recycleEdge - poleWidth)
            {
                pole.active = false;
                pole.t.gameObject.SetActive(false);
                poles[i] = pole;
            }
            else
            {
                pole.t.localPosition = p;
            }
        }
    }

    private float RandomBandY(float viewH)
    {
        // Pick a Y inside the top OR bottom window strip (just outside the gameplay area).
        float halfH = viewH * 0.5f;
        float stripInner = halfH * (1f - 2f * bandWindowStripFraction);
        bool topStrip = Random.value < 0.5f;
        return topStrip
            ? Random.Range(stripInner, halfH)
            : Random.Range(-halfH, -stripInner);
    }

    private void TrySpawnPole(float viewW)
    {
        // Find next inactive pole in the pool.
        for (int attempt = 0; attempt < poles.Count; attempt++)
        {
            int idx = (nextPoleIndex + attempt) % poles.Count;
            Pole pole = poles[idx];
            if (!pole.active)
            {
                Vector3 p = pole.t.localPosition;
                p.x = viewW * 0.7f + poleWidth;
                p.y = 0f;
                pole.t.localPosition = p;
                pole.t.gameObject.SetActive(true);
                pole.active = true;
                poles[idx] = pole;
                nextPoleIndex = (idx + 1) % poles.Count;
                return;
            }
        }
    }
}
