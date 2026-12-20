using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFader : MonoBehaviour
{
    [Header("Overlay")]
    [SerializeField] private CanvasGroup fadeGroup;
    [SerializeField] private float fadeDuration = 0.75f;

    [Header("Startup")]
    [SerializeField] private bool fadeInOnStart = true;

    private bool isTransitioning;

    private void Start()
    {
        if (fadeGroup == null) return;

        if (fadeInOnStart)
        {
            fadeGroup.alpha = 1f;
            fadeGroup.blocksRaycasts = true;
            StartCoroutine(FadeRoutine(1f, 0f, null));
        }
        else
        {
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;
        }
    }

    public void LoadScene(string sceneName)
    {
        if (isTransitioning) return;
        StartCoroutine(FadeRoutine(0f, 1f, () => SceneManager.LoadScene(sceneName)));
    }

    private IEnumerator FadeRoutine(float from, float to, System.Action onComplete)
    {
        isTransitioning = true;
        fadeGroup.blocksRaycasts = true;

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            fadeGroup.alpha = Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        fadeGroup.alpha = to;
        fadeGroup.blocksRaycasts = to > 0.01f;
        isTransitioning = false;

        onComplete?.Invoke();
    }
}
