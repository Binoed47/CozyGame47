using System.Collections;
using UnityEngine;

public enum WashTool
{
    Sponge,
    Water,
    Microfiber
}

public enum SpotState
{
    Dirt,
    Foam,
    Water,
    Clean
}

public class DirtSpot : MonoBehaviour
{
    [SerializeField] private SpriteRenderer dirtRenderer;
    [SerializeField] private SpriteRenderer foamRenderer;
    [SerializeField] private SpriteRenderer waterRenderer;
    [SerializeField] private SpotState state = SpotState.Dirt;
    [SerializeField] private float fadeDuration = 0.25f;

    private Coroutine fadeRoutine;
    private bool isTransitioning;

    public SpotState State => state;
    public float CleanProgress => (int)state / 3f;

    private void Awake()
    {
        ResetLayer(dirtRenderer, state == SpotState.Dirt);
        ResetLayer(foamRenderer, state == SpotState.Foam);
        ResetLayer(waterRenderer, state == SpotState.Water);
    }

    public void ResetSpot()
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
            fadeRoutine = null;
        }

        isTransitioning = false;
        state = SpotState.Dirt;
        ResetLayer(dirtRenderer, true);
        ResetLayer(foamRenderer, false);
        ResetLayer(waterRenderer, false);
    }

    public bool TryClean(WashTool tool, out string message)
    {
        if (isTransitioning)
        {
            message = string.Empty;
            return false;
        }

        SpriteRenderer previousRenderer = GetRenderer(state);

        switch (state)
        {
            case SpotState.Dirt:
                if (tool != WashTool.Sponge)
                {
                    message = "Use sponge first!";
                    return false;
                }
                state = SpotState.Foam;
                message = "Soaped!";
                break;

            case SpotState.Foam:
                if (tool != WashTool.Water)
                {
                    message = "Need water!";
                    return false;
                }
                state = SpotState.Water;
                message = "Rinsed!";
                break;

            case SpotState.Water:
                if (tool != WashTool.Microfiber)
                {
                    message = "Wipe with microfiber!";
                    return false;
                }
                state = SpotState.Clean;
                message = "Sparkling!";
                break;

            default:
                message = string.Empty;
                return false;
        }

        SpriteRenderer nextRenderer = GetRenderer(state);
        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeLayers(previousRenderer, nextRenderer));
        return true;
    }

    private IEnumerator FadeLayers(SpriteRenderer from, SpriteRenderer to)
    {
        isTransitioning = true;

        if (to != null)
        {
            to.enabled = true;
            SetAlpha(to, 0f);
        }

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);

            if (from != null)
                SetAlpha(from, 1f - t);

            if (to != null)
                SetAlpha(to, t);

            yield return null;
        }

        if (from != null)
        {
            SetAlpha(from, 1f);
            from.enabled = false;
        }

        if (to != null)
            SetAlpha(to, 1f);

        isTransitioning = false;
        fadeRoutine = null;
    }

    private SpriteRenderer GetRenderer(SpotState spotState)
    {
        switch (spotState)
        {
            case SpotState.Dirt: return dirtRenderer;
            case SpotState.Foam: return foamRenderer;
            case SpotState.Water: return waterRenderer;
            default: return null;
        }
    }

    private static void ResetLayer(SpriteRenderer renderer, bool visible)
    {
        renderer.enabled = visible;
        SetAlpha(renderer, 1f);
    }

    private static void SetAlpha(SpriteRenderer renderer, float alpha)
    {
        Color color = renderer.color;
        color.a = alpha;
        renderer.color = color;
    }
}
