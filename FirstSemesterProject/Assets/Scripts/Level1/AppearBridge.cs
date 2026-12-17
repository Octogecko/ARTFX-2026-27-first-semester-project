using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class AppearBridge : MonoBehaviour, IInteraction
{
    public Tilemap tilemap;
    public Color alphaColor = Color.white;
    public Color hiddenColor = new Color(1f, 1f, 1f, 0f);
    public float revealDuration = 5f;
    public float fadeDuration = 0.3f;

    public bool isRevealed = false;

    private Coroutine fadeRoutine;

    void Start()
    {
        // Cache le chemin au départ
        if (tilemap != null)
            tilemap.color = hiddenColor;
    }

    void IInteraction.Interact()
    {
        // Évite de relancer si le chemin est déjà visible
        if (tilemap != null && !isRevealed)
        {
            RevealPath();
            Invoke(nameof(HidePath), revealDuration);
        }
    }

    public void EnterInteraction()
    {
        InteractionUI.Instance.VisibleInteraction("Activate button");
    }

    public void ExitInteraction()
    {
        InteractionUI.Instance.HideInteraction();
    }

    public void RevealPath()
    {
        isRevealed = true;
        FadeTo(alphaColor);
    }

    public void HidePath()
    {
        isRevealed = false;
        FadeTo(hiddenColor);
    }

    private void FadeTo(Color target)
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);

        if (fadeDuration <= 0f)
            tilemap.color = target;
        else
            fadeRoutine = StartCoroutine(FadeRoutine(target));
    }

    private IEnumerator FadeRoutine(Color target)
    {
        Color start = tilemap.color;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / fadeDuration;
            tilemap.color = Color.Lerp(start, target, t);
            yield return null;
        }

        tilemap.color = target;
        fadeRoutine = null;
    }
}