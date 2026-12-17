using UnityEngine;

public class FloatingLogSpawner : MonoBehaviour
{
    [SerializeField] private CarWash carWash;
    [SerializeField] private FloatingText textPrefab;
    [SerializeField] private RectTransform container;
    [SerializeField] private Camera uiCamera;
    [SerializeField] private Vector2 offset = new Vector2(0f, 40f);
    [SerializeField] private float spawnCooldown = 0.7f;
    [SerializeField] private Color soapedColor = new Color(1f, 0.88f, 0.4f, 1f);
    [SerializeField] private Color rinsedColor = new Color(0.22f, 0.74f, 0.97f, 1f);
    [SerializeField] private Color sparklingColor = new Color(0.29f, 0.87f, 0.5f, 1f);
    [SerializeField] private Color warningColor = new Color(0.98f, 0.44f, 0.52f, 1f);

    private float nextSpawnTime;

    private void OnEnable()
    {
        carWash.OnFeedbackAt += SpawnText;
    }

    private void OnDisable()
    {
        carWash.OnFeedbackAt -= SpawnText;
    }

    private void SpawnText(Vector3 worldPos, string message)
    {
        if (Time.time < nextSpawnTime)
            return;

        nextSpawnTime = Time.time + spawnCooldown;

        Vector2 screenPos = uiCamera.WorldToScreenPoint(worldPos);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(container, screenPos, uiCamera, out Vector2 localPos);

        FloatingText instance = Instantiate(textPrefab, container);
        instance.GetComponent<RectTransform>().anchoredPosition = localPos + offset;
        instance.Show(message, PickColor(message));
    }

    private Color PickColor(string message)
    {
        switch (message)
        {
            case "Soaped!": return soapedColor;
            case "Rinsed!": return rinsedColor;
            case "Sparkling!": return sparklingColor;
            default: return warningColor;
        }
    }
}
