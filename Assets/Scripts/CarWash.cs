using System;
using UnityEngine;

public class CarWash : MonoBehaviour
{
    [SerializeField] private DirtSpot[] dirtSpots;
    [SerializeField] private WashTool currentTool = WashTool.Sponge;

    private bool completed;

    public WashTool CurrentTool => currentTool;

    public event Action<float> OnCleanlinessChanged;
    public event Action<WashTool> OnToolChanged;
    public event Action<string> OnFeedback;
    public event Action OnWashCompleted;

    private void Start()
    {
        OnToolChanged?.Invoke(currentTool);
        OnCleanlinessChanged?.Invoke(CalculateCleanliness());
    }

    public void SelectTool(WashTool tool)
    {
        currentTool = tool;
        OnToolChanged?.Invoke(currentTool);
    }

    public bool TryCleanSpot(DirtSpot spot)
    {
        if (spot == null)
            return false;

        bool cleaned = spot.TryClean(currentTool, out string message);
        if (!string.IsNullOrEmpty(message))
            OnFeedback?.Invoke(message);

        if (!cleaned)
            return false;

        float cleanliness = CalculateCleanliness();
        OnCleanlinessChanged?.Invoke(cleanliness);

        if (cleanliness >= 1f && !completed)
        {
            completed = true;
            OnWashCompleted?.Invoke();
        }

        return true;
    }

    public float CalculateCleanliness()
    {
        if (dirtSpots == null || dirtSpots.Length == 0)
            return 0f;

        float total = 0f;
        for (int i = 0; i < dirtSpots.Length; i++)
        {
            if (dirtSpots[i] != null)
                total += dirtSpots[i].CleanProgress;
        }

        return total / dirtSpots.Length;
    }
}
