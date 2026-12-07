using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class ZoneTitleBanner : MonoBehaviour
{
    [Header("Zone Name")]
    public string zoneName = "ZONE 1 — THE SHATTERED ARCHES";

    [Header("Timings (Seconds)")]
    public float fadeInDuration = 0.4f;
    public float visibleDuration = 2.0f;
    public float fadeOutDuration = 0.6f;

    private CanvasGroup canvasGroup;
    private Text legacyText;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        legacyText = GetComponent<Text>();
        canvasGroup.alpha = 0f;
    }

    void Start()
    {
        ShowBanner(zoneName);
    }

    public void ShowBanner(string title)
    {
        if (legacyText != null && !string.IsNullOrEmpty(title))
            legacyText.text = title;

        StopAllCoroutines();
        StartCoroutine(BannerRoutine());
    }

    IEnumerator BannerRoutine()
    {
        // Fade In
        float t = 0f;
        while (t < fadeInDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Clamp01(t / fadeInDuration);
            yield return null;
        }
        canvasGroup.alpha = 1f;

        // Stay visible for 2 seconds
        yield return new WaitForSeconds(visibleDuration);

        // Fade Out
        t = 0f;
        while (t < fadeOutDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = 1f - Mathf.Clamp01(t / fadeOutDuration);
            yield return null;
        }
        canvasGroup.alpha = 0f;
    }
}