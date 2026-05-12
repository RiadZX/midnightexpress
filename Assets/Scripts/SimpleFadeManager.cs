using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Auto-instantiating Singleton that handles simple screen fades.
// No setup required - just call SimpleFadeManager.Instance.FadeOut(...)
public class SimpleFadeManager : MonoBehaviour
{
    private static SimpleFadeManager instance;

    public static SimpleFadeManager Instance
    {
        get
        {
            if (instance == null)
            {
                // Create a persistent hidden GameObject to hold this manager
                GameObject go = new GameObject("SimpleFadeManager");
                instance = go.AddComponent<SimpleFadeManager>();
                DontDestroyOnLoad(go);
            }
            return instance;
        }
    }

    private Canvas fadeCanvas;
    private Image fadeImage;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        instance = this;
        DontDestroyOnLoad(gameObject);
        SetupUI();
    }

    private void SetupUI()
    {
        if (fadeCanvas != null) return;

        // Create Canvas
        GameObject canvasObj = new GameObject("FadeCanvas");
        canvasObj.transform.SetParent(transform);
        fadeCanvas = canvasObj.AddComponent<Canvas>();
        fadeCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        fadeCanvas.sortingOrder = 999; // Ensure it renders on top of everything

        // Create Fade Image
        GameObject imageObj = new GameObject("FadeImage");
        imageObj.transform.SetParent(canvasObj.transform, false);
        fadeImage = imageObj.AddComponent<Image>();
        fadeImage.color = new Color(0f, 0f, 0f, 0f);
        fadeImage.raycastTarget = false; // Don't block UI clicks while transparent

        // Stretch to fill screen
        RectTransform rt = fadeImage.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;
    }

    public IEnumerator FadeOut(float duration, Color fadeColor)
    {
        if (fadeImage == null) yield break;

        fadeImage.raycastTarget = true; // Block UI clicks during fade
        
        float time = 0f;
        Color startColor = fadeImage.color;
        Color endColor = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 1f);

        while (time < duration)
        {
            fadeImage.color = Color.Lerp(startColor, endColor, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        fadeImage.color = endColor;
    }

    public IEnumerator FadeIn(float duration)
    {
        if (fadeImage == null) yield break;

        float time = 0f;
        Color startColor = fadeImage.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);

        while (time < duration)
        {
            fadeImage.color = Color.Lerp(startColor, endColor, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        fadeImage.color = endColor;
        fadeImage.raycastTarget = false; // Allow UI clicks again
    }
}

