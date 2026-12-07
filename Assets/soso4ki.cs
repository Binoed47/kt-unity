using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFader : MonoBehaviour
{
    [SerializeField] private CanvasGroup fadeGroup;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private bool fadeOutOnStart = true;

    private bool isTransitioning;

    private void Start()
    {
        if (fadeOutOnStart && fadeGroup != null)
        {
            fadeGroup.alpha = 1f;
            fadeGroup.blocksRaycasts = true;
            StartCoroutine(FadeRoutine(0f));
        }
        else if (fadeGroup != null)
        {
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;
        }
    }

    public void LoadSceneWithFade(string sceneName)
    {
        if (!isTransitioning)
        {
            StartCoroutine(TransitionRoutine(sceneName));
        }
    }

    private IEnumerator TransitionRoutine(string sceneName)
    {
        isTransitioning = true;
        yield return StartCoroutine(FadeRoutine(1f));
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator FadeRoutine(float targetAlpha)
    {
        if (fadeGroup == null)
        {
            yield break;
        }

        fadeGroup.blocksRaycasts = true;
        float startAlpha = fadeGroup.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadeGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / fadeDuration);
            yield return null;
        }

        fadeGroup.alpha = targetAlpha;
        fadeGroup.blocksRaycasts = targetAlpha > 0.01f;
    }
}