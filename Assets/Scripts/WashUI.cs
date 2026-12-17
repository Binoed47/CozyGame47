using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WashUI : MonoBehaviour
{
    [SerializeField] private CarWash carWash;
    [SerializeField] private Image fillImage;
    [SerializeField] private TMP_Text percentText;

    private void OnEnable()
    {
        if (carWash != null)
            carWash.OnCleanlinessChanged += UpdateCleanliness;
    }

    private void OnDisable()
    {
        if (carWash != null)
            carWash.OnCleanlinessChanged -= UpdateCleanliness;
    }

    private void UpdateCleanliness(float value)
    {
        float clamped = Mathf.Clamp01(value);

        if (fillImage != null)
            fillImage.fillAmount = clamped;

        if (percentText != null)
            percentText.text = $"{Mathf.RoundToInt(clamped * 100f)}%";
    }
}
