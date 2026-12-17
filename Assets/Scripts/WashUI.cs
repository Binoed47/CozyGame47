using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WashUI : MonoBehaviour
{
    [SerializeField] private CarWash carWash;
    [SerializeField] private Image fillImage;
    [SerializeField] private TMP_Text percentText;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private Button spongeButton;
    [SerializeField] private Button waterButton;
    [SerializeField] private Button microfiberButton;
    [SerializeField] private Color normalButtonColor = new Color(0.141f, 0.188f, 0.259f, 1f);
    [SerializeField] private Color selectedButtonColor = new Color(0.24f, 0.36f, 0.50f, 1f);

    private void Awake()
    {
        if (spongeButton != null)
            spongeButton.onClick.AddListener(() => SelectTool(WashTool.Sponge));

        if (waterButton != null)
            waterButton.onClick.AddListener(() => SelectTool(WashTool.Water));

        if (microfiberButton != null)
            microfiberButton.onClick.AddListener(() => SelectTool(WashTool.Microfiber));
    }

    private void OnEnable()
    {
        if (carWash == null)
            return;

        carWash.OnCleanlinessChanged += UpdateCleanliness;
        carWash.OnToolChanged += UpdateTool;
        carWash.OnFeedback += ShowFeedback;
        carWash.OnWashCompleted += ShowCompleted;
    }

    private void OnDisable()
    {
        if (carWash == null)
            return;

        carWash.OnCleanlinessChanged -= UpdateCleanliness;
        carWash.OnToolChanged -= UpdateTool;
        carWash.OnFeedback -= ShowFeedback;
        carWash.OnWashCompleted -= ShowCompleted;
    }

    private void SelectTool(WashTool tool)
    {
        if (carWash != null)
            carWash.SelectTool(tool);
    }

    private void UpdateCleanliness(float value)
    {
        float clamped = Mathf.Clamp01(value);

        if (fillImage != null)
            fillImage.fillAmount = clamped;

        if (percentText != null)
            percentText.text = string.Format("{0:0}%", clamped * 100f);
    }

    private void UpdateTool(WashTool tool)
    {
        SetButtonHighlight(spongeButton, tool == WashTool.Sponge);
        SetButtonHighlight(waterButton, tool == WashTool.Water);
        SetButtonHighlight(microfiberButton, tool == WashTool.Microfiber);

        if (hintText != null)
            hintText.text = string.Format("Tool: {0} — hold LMB on spots", tool);
    }

    private void ShowFeedback(string message)
    {
        if (hintText != null)
            hintText.text = message;
    }

    private void ShowCompleted()
    {
        if (hintText != null)
            hintText.text = "Car is spotless! (100%)";
    }

    private void SetButtonHighlight(Button button, bool selected)
    {
        if (button == null || button.image == null)
            return;

        button.image.color = selected ? selectedButtonColor : normalButtonColor;
    }
}
