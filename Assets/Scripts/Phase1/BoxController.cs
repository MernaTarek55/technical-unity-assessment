using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public enum BoxType { RedBoxText, GreenBoxText, BlueBoxText, YellowBoxText }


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

    
    public void SetTarget(Vector2 newSize, Vector2 newPos)
    {
        
        rectTransform.DOKill();

        
        rectTransform.DOSizeDelta(newSize, animationDuration)
            .SetEase(Ease.OutSine)
            .OnUpdate(() => UpdateInternalUI(rectTransform.sizeDelta)); 

        
        rectTransform.DOAnchorPos(newPos, animationDuration)
            .SetEase(Ease.OutSine);
    }

    
    private void UpdateInternalUI(Vector2 size)
    {
        
        if (maskRect != null)
        {
            maskRect.sizeDelta = new Vector2(size.x - maskSizeReduction, size.y - maskSizeReduction);
        }

        if (textPanel != null && boxText != null) 
        {
            float targetWidth = size.x - textWidthPadding; 
            
            textPanel.sizeDelta = new Vector2(targetWidth, textPanel.sizeDelta.y);
            boxText.ForceMeshUpdate();

            float targetHeight = boxText.preferredHeight + textHeightPadding;

            textPanel.sizeDelta = new Vector2(targetWidth, targetHeight);
            
            textPanel.anchoredPosition = new Vector2(textPanel.sizeDelta.x * 0.5f, 0f); 
        }
    }

    public BoxType GetBoxType() => boxType;

    public void SetText(string text)
    {
        if (boxText != null)
        {
            boxText.text = text;
            UpdateInternalUI(rectTransform.sizeDelta);
        }
    }
}
