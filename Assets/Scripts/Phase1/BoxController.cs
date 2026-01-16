using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public enum BoxType { RedBoxText, GreenBoxText, BlueBoxText, YellowBoxText }

/// <summary>
/// Controls the size, position, and internal UI of a single box in Phase 1.
/// Uses DOTween for smooth, clean animation.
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

    /// <summary>
    /// Starts the animation to a new size and position using DOTween.
    /// Safely kills running tweens before starting new ones to allow interruption.
    /// </summary>
    public void SetTarget(Vector2 newSize, Vector2 newPos)
    {
        // Kill any existing tweens on this object to prevent conflicts
        rectTransform.DOKill();

        // Animate Size
        rectTransform.DOSizeDelta(newSize, animationDuration)
            .SetEase(Ease.OutSine)
            .OnUpdate(() => UpdateInternalUI(rectTransform.sizeDelta)); // Update mask/text content during animation

        // Animate Position
        rectTransform.DOAnchorPos(newPos, animationDuration)
            .SetEase(Ease.OutSine);
    }

    /// <summary>
    /// Updates internal UI elements (Mask, Text Panel) based on current size.
    /// </summary>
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
