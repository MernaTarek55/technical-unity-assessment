using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public enum BoxType { RedBoxText, GreenBoxText, BlueBoxText, YellowBoxText }

/// <summary>
/// Controls the size, position, and internal UI of a single box in Phase 1.
/// </summary>
public class BoxController : MonoBehaviour
{
    [Header("Box Settings")]
    [SerializeField] private BoxType boxType;

    [Header("UI References")]
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private RectTransform maskRect;
    [SerializeField] private RectTransform textPanel;
    [SerializeField] private TextMeshProUGUI boxText;

    [Header("Layout Settings")]
    [SerializeField] private float textWidthPadding = 40f;
    [SerializeField] private float textHeightPadding = 50f;
    [SerializeField] private float maskSizeReduction = 30f;
    [SerializeField] private float animationDuration = 1f;

    private Coroutine animationCoroutine;
    private Vector2 startSize;
    private Vector2 targetSize;
    private Vector2 startPosition;
    private Vector2 targetPosition;

    /// <summary>
    /// Starts the animation to a new size and position.
    /// Supports interruption by new animation calls.
    /// </summary>
    public void SetTarget(Vector2 newSize, Vector2 newPos)
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }
        
        startSize = rectTransform.sizeDelta;
        targetSize = newSize;

        startPosition = rectTransform.anchoredPosition;
        targetPosition = newPos;

        animationCoroutine = StartCoroutine(AnimateLayout());
    }

    private IEnumerator AnimateLayout()
    {
        float timer = 0f;

        while (timer < animationDuration)
        {
            timer += Time.deltaTime;
            float t = timer / animationDuration;
            
            // Sine Ease Out animation
            float easedT = Mathf.Sin(t * Mathf.PI * 0.5f);
            
            ApplyLayout(
                Vector2.Lerp(startSize, targetSize, easedT),
                Vector2.Lerp(startPosition, targetPosition, easedT)
            );
            
            yield return null;
        }

        ApplyLayout(targetSize, targetPosition);
        animationCoroutine = null;
    }

    /// <summary>
    /// Applies the size and position to the rect transform and updates internal UI.
    /// </summary>
    private void ApplyLayout(Vector2 size, Vector2 position)
    {
        rectTransform.sizeDelta = size;
        rectTransform.anchoredPosition = position;
        
        UpdateInternalUI(size);
    }

    private void UpdateInternalUI(Vector2 size)
    {
        // 1. Update Mask Size (Width - 30, Height - 30)
        if (maskRect != null)
        {
            maskRect.sizeDelta = new Vector2(size.x - maskSizeReduction, size.y - maskSizeReduction);
        }

        // 2. Update Text Panel (Dynamic height based on content)
        if (textPanel != null && boxText != null) 
        {
            float targetWidth = size.x - textWidthPadding; 
            
            // Update width first to let TextMeshPro calculate word wrap
            textPanel.sizeDelta = new Vector2(targetWidth, textPanel.sizeDelta.y);
            boxText.ForceMeshUpdate();

            float targetHeight = boxText.preferredHeight + textHeightPadding;

            // Apply final dimensions to text panel
            textPanel.sizeDelta = new Vector2(targetWidth, targetHeight);
            
            // Anchor from the top
            textPanel.anchoredPosition = new Vector2(textPanel.sizeDelta.x * 0.5f, 0f); 
        }
    }

    public BoxType GetBoxType() => boxType;

    public void SetText(string text)
    {
        if (boxText != null)
        {
            boxText.text = text;
            // Immediate update of internal UI
            UpdateInternalUI(rectTransform.sizeDelta);
        }
    }
}
