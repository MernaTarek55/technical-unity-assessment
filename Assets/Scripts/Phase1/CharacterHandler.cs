using UnityEngine;

public class CharacterHandler : MonoBehaviour
{
    [SerializeField] private CharacterType type;
    [SerializeField] private RectTransform containerBox;
    [SerializeField] private Animator animator;
    
    public enum CharacterType { Man, Doctor }
    
    [SerializeField] private Vector3 positionOffset;

    private void Update()
    {
        if (containerBox == null) return;

        // Position at bottom center of the container box
        Vector3[] corners = new Vector3[4];
        containerBox.GetWorldCorners(corners);
        
        // Bottom center is average of corners[0] (bottom-left) and corners[3] (bottom-right)
        Vector3 bottomCenter = (corners[0] + corners[3]) * 0.5f;
        transform.position = bottomCenter + positionOffset;

        // Scale logic: The task says characters must scale up and down along with their box
        // without distortion to their model scale.
        // We use the minimum of width and height to ensure they fit correctly.
        float referenceSize = 200f; // Size at which scale is 1
        float currentWidth = containerBox.rect.width;
        float currentHeight = containerBox.rect.height;
        float currentSize = Mathf.Min(currentWidth, currentHeight);
        float scaleFactor = currentSize / referenceSize;
        
        transform.localScale = Vector3.one * scaleFactor * 70f;
    }
}
