using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class UIMouseParallax : MonoBehaviour
{
    [Header("Parallax Settings")]
    [Tooltip("How far this layer moves. Use negative values for opposite movement.")]
    public float parallaxStrength = 20f;

    [Tooltip("Higher values make the movement snappier; lower values make it floatier.")]
    public float smoothSpeed = 5f;

    private RectTransform rectTransform;
    private Vector2 startPosition;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        // Store the initial UI position so we offset relative to it
        startPosition = rectTransform.anchoredPosition;
    }

    void Update()
    {
        // 1. Normalize mouse position from [0, ScreenWidth/Height] to [-1, 1]
        float mouseX = (Input.mousePosition.x / Screen.width) * 2f - 1f;
        float mouseY = (Input.mousePosition.y / Screen.height) * 2f - 1f;

      
        mouseX = Mathf.Clamp(mouseX, -1f, 1f);
        mouseY = Mathf.Clamp(mouseY, -1f, 1f);

        // 2. Calculate the target position based on strength
        Vector2 targetOffset = new Vector2(mouseX * parallaxStrength, mouseY * parallaxStrength);
        Vector2 targetPosition = startPosition + targetOffset;

        // 3. Smoothly interpolate to the target position
        rectTransform.anchoredPosition = Vector2.Lerp(
            rectTransform.anchoredPosition,
            targetPosition,
            Time.unscaledDeltaTime * smoothSpeed // unscaledDeltaTime keeps it working if the game is paused!
        );
    }
}