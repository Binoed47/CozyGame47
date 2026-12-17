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

    public SpotState State => state;
    public float CleanProgress => (int)state / 3f;

    private void Awake()
    {
        UpdateLayers();
    }

    public bool TryClean(WashTool tool, out string message)
    {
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

        UpdateLayers();
        return true;
    }

    private void UpdateLayers()
    {
        if (dirtRenderer != null)
            dirtRenderer.enabled = state == SpotState.Dirt;

        if (foamRenderer != null)
            foamRenderer.enabled = state == SpotState.Foam;

        if (waterRenderer != null)
            waterRenderer.enabled = state == SpotState.Water;
    }
}
