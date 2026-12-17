using TMPro;
using UnityEngine;

public class FloatingText : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private float riseSpeed = 70f;
    [SerializeField] private float duration = 0.85f;

    private RectTransform rectTransform;
    private float elapsed;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void Show(string message, Color color)
    {
        label.text = message;
        label.color = color;
        elapsed = 0f;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        rectTransform.anchoredPosition += Vector2.up * (riseSpeed * Time.deltaTime);
        label.alpha = 1f - Mathf.Clamp01(elapsed / duration);

        if (elapsed >= duration)
            Destroy(gameObject);
    }
}
