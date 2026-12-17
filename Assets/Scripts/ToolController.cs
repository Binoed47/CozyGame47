using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ToolController : MonoBehaviour
{
    [SerializeField] private CarWash carWash;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform toolCursor;
    [SerializeField] private SpriteRenderer toolRenderer;
    [SerializeField] private Sprite spongeSprite;
    [SerializeField] private Sprite waterSprite;
    [SerializeField] private Sprite microfiberSprite;
    [SerializeField] private LayerMask dirtLayerMask = ~0;
    [SerializeField] private float scrubCooldown = 0.2f;

    private float nextScrubTime;

    private void OnEnable()
    {
        if (carWash != null)
            carWash.OnToolChanged += UpdateToolSprite;
    }

    private void OnDisable()
    {
        if (carWash != null)
            carWash.OnToolChanged -= UpdateToolSprite;
    }

    private void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (carWash != null)
            UpdateToolSprite(carWash.CurrentTool);
    }

    private void Update()
    {
        if (carWash == null)
            return;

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
        if (mouse == null || mainCamera == null)
            return;

        Vector2 screenPos = mouse.position.ReadValue();
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -mainCamera.transform.position.z));
        worldPos.z = 0f;

        if (toolCursor != null)
            toolCursor.position = worldPos;

        if (!mouse.leftButton.isPressed)
            return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (Time.time < nextScrubTime)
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
        if (toolRenderer == null)
            return;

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
