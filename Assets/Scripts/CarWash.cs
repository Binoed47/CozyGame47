using System;
using UnityEngine;

public class CarWash : MonoBehaviour
{
    [SerializeField] private DirtSpot[] dirtSpots;
    [SerializeField] private SpriteRenderer carRenderer;
    [SerializeField] private Sprite[] carSprites;
    [SerializeField] private string[] carNames;
    [SerializeField] private WashTool currentTool = WashTool.Sponge;

    private int levelIndex;
    private bool completed;

    public WashTool CurrentTool => currentTool;
    public int LevelIndex => levelIndex;
    public int LevelCount => carSprites.Length;

    public event Action<float> OnCleanlinessChanged;
    public event Action<WashTool> OnToolChanged;
    public event Action<string> OnFeedback;
    public event Action<Vector3, string> OnFeedbackAt;
    public event Action<Vector3, WashTool> OnSpotCleaned;
    public event Action<int, int, string> OnLevelChanged;
    public event Action OnWashCompleted;

    private void Start()
    {
        Application.targetFrameRate = 60;
        LoadLevel(0);
    }

    public void NextLevel()
    {
        LoadLevel((levelIndex + 1) % LevelCount);
    }

    public void LoadLevel(int index)
    {
        levelIndex = Mathf.Clamp(index, 0, LevelCount - 1);
        completed = false;
        carRenderer.sprite = carSprites[levelIndex];

        for (int i = 0; i < dirtSpots.Length; i++)
            dirtSpots[i].ResetSpot();

        string carName = levelIndex < carNames.Length ? carNames[levelIndex] : $"Car {levelIndex + 1}";

        currentTool = WashTool.Sponge;
        OnLevelChanged?.Invoke(levelIndex, LevelCount, carName);
        OnToolChanged?.Invoke(currentTool);
        OnCleanlinessChanged?.Invoke(0f);
    }

    public void SelectTool(WashTool tool)
    {
        currentTool = tool;
        OnToolChanged?.Invoke(currentTool);
    }

    public bool TryCleanSpot(DirtSpot spot)
    {
        bool cleaned = spot.TryClean(currentTool, out string message);
        if (!string.IsNullOrEmpty(message))
        {
            OnFeedback?.Invoke(message);
            OnFeedbackAt?.Invoke(spot.transform.position, message);
        }

        if (!cleaned)
            return false;

        OnSpotCleaned?.Invoke(spot.transform.position, currentTool);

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
        float total = 0f;
        for (int i = 0; i < dirtSpots.Length; i++)
            total += dirtSpots[i].CleanProgress;

        return total / dirtSpots.Length;
    }
}
