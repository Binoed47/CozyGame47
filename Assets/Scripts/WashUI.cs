using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WashUI : MonoBehaviour
{
    [SerializeField] private CarWash carWash;
    [SerializeField] private AudioController audioController;
    [SerializeField] private Image fillImage;
    [SerializeField] private TMP_Text percentText;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private Button spongeButton;
    [SerializeField] private Button waterButton;
    [SerializeField] private Button microfiberButton;
    [SerializeField] private Button nextCarButton;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Color normalButtonColor = new Color(0.141f, 0.188f, 0.259f, 1f);
    [SerializeField] private Color selectedButtonColor = new Color(0.24f, 0.36f, 0.50f, 1f);

    private void Awake()
    {
        spongeButton.onClick.AddListener(() => carWash.SelectTool(WashTool.Sponge));
        waterButton.onClick.AddListener(() => carWash.SelectTool(WashTool.Water));
        microfiberButton.onClick.AddListener(() => carWash.SelectTool(WashTool.Microfiber));

        nextCarButton.onClick.AddListener(() => carWash.NextLevel());
        nextCarButton.gameObject.SetActive(false);

        volumeSlider.onValueChanged.AddListener(audioController.SetMasterVolume);
        audioController.SetMasterVolume(volumeSlider.value);
    }

    private void OnEnable()
    {
        carWash.OnCleanlinessChanged += UpdateCleanliness;
        carWash.OnToolChanged += UpdateTool;
        carWash.OnFeedback += ShowFeedback;
        carWash.OnLevelChanged += UpdateLevel;
        carWash.OnWashCompleted += ShowCompleted;
    }

    private void OnDisable()
    {
        carWash.OnCleanlinessChanged -= UpdateCleanliness;
        carWash.OnToolChanged -= UpdateTool;
        carWash.OnFeedback -= ShowFeedback;
        carWash.OnLevelChanged -= UpdateLevel;
        carWash.OnWashCompleted -= ShowCompleted;
    }

    private void UpdateLevel(int index, int count, string carName)
    {
        levelText.text = string.Format("Level {0}/{1} — {2}", index + 1, count, carName);
        nextCarButton.gameObject.SetActive(false);
    }

    private void UpdateCleanliness(float value)
    {
        float clamped = Mathf.Clamp01(value);
        fillImage.fillAmount = clamped;
        percentText.text = string.Format("{0:0}%", clamped * 100f);
    }

    private void UpdateTool(WashTool tool)
    {
        spongeButton.image.color = tool == WashTool.Sponge ? selectedButtonColor : normalButtonColor;
        waterButton.image.color = tool == WashTool.Water ? selectedButtonColor : normalButtonColor;
        microfiberButton.image.color = tool == WashTool.Microfiber ? selectedButtonColor : normalButtonColor;
        hintText.text = string.Format("Tool: {0} — hold LMB on spots", tool);
    }

    private void ShowFeedback(string message)
    {
        hintText.text = message;
    }

    private void ShowCompleted()
    {
        hintText.text = "Car is spotless! (100%)";
        nextCarButton.gameObject.SetActive(true);
    }
}
