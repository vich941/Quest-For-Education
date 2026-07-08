using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class UIFader : MonoBehaviour
{
    [SerializeField] private float duration = 0.4f;
    private CanvasGroup cg;

    void Awake()
    {
        cg = GetComponent<CanvasGroup>();
        if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();
        cg.blocksRaycasts = false;
        cg.alpha = 0f; // start transparent
    }

    public IEnumerator FadeIn()
    {
        yield return FadeTo(0f);
    }

    public IEnumerator FadeOut()
    {
        yield return FadeTo(1f);
    }

    private IEnumerator FadeTo(float target)
    {
        float start = cg.alpha;
        float t = 0f;
        while (t < duration)
        {
            cg.alpha = Mathf.Lerp(start, target, t / duration);
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        cg.alpha = target;
    }
}
