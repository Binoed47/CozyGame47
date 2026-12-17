using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ToolController : MonoBehaviour
{
    [SerializeField] private CarWash carWash;
    [SerializeField] private AudioController audioController;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform toolCursor;
    [SerializeField] private SpriteRenderer toolRenderer;
    [SerializeField] private Animator toolAnimator;
    [SerializeField] private Sprite spongeSprite;
    [SerializeField] private Sprite waterSprite;
    [SerializeField] private Sprite microfiberSprite;
    [SerializeField] private LayerMask dirtLayerMask = ~0;
    [SerializeField] private float scrubCooldown = 0.2f;

    private float nextScrubTime;

    private void OnEnable()
    {
        carWash.OnToolChanged += UpdateToolSprite;
    }

    private void OnDisable()
    {
        carWash.OnToolChanged -= UpdateToolSprite;
        toolAnimator.SetBool("IsScrubbing", false);
        audioController.SetScrubbing(false, WashTool.Sponge);
    }

    private void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        UpdateToolSprite(carWash.CurrentTool);
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.digit1Key.wasPressedThisFrame)
                carWash.SelectTool(WashTool.Sponge);
            else if (keyboard.digit2Key.wasPressedThisFrame)
                carWash.SelectTool(WashTool.Water);
            else if (keyboard.digit3Key.wasPressedThisFrame)
                carWash.SelectTool(WashTool.Microfiber);
        }

        var mouse = Mouse.current;
        if (mouse == null)
            return;

        Vector2 screenPos = mouse.position.ReadValue();
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -mainCamera.transform.position.z));
        worldPos.z = 0f;
        toolCursor.position = worldPos;

        bool pointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        bool isScrubbing = mouse.leftButton.isPressed && !pointerOverUI;

        toolAnimator.SetBool("IsScrubbing", isScrubbing);
        audioController.SetScrubbing(isScrubbing, carWash.CurrentTool);

        if (!isScrubbing || Time.time < nextScrubTime)
            return;

        Collider2D hit = Physics2D.OverlapPoint(worldPos, dirtLayerMask);
        if (hit != null && hit.TryGetComponent(out DirtSpot spot))
        {
            carWash.TryCleanSpot(spot);
            nextScrubTime = Time.time + scrubCooldown;
        }
    }

    private void UpdateToolSprite(WashTool tool)
    {
        switch (tool)
        {
            case WashTool.Sponge:
                toolRenderer.sprite = spongeSprite;
                break;
            case WashTool.Water:
                toolRenderer.sprite = waterSprite;
                break;
            case WashTool.Microfiber:
                toolRenderer.sprite = microfiberSprite;
                break;
        }
    }
}
