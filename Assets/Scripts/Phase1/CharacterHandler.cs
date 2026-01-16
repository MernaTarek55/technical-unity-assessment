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

        Vector3[] corners = new Vector3[4];
        containerBox.GetWorldCorners(corners);
        
        Vector3 bottomCenter = (corners[0] + corners[3]) * 0.5f;
        transform.position = bottomCenter + positionOffset;

        float referenceSize = 200f; 
        float currentWidth = containerBox.rect.width;
        float currentHeight = containerBox.rect.height;
        float currentSize = Mathf.Min(currentWidth, currentHeight);
        float scaleFactor = currentSize / referenceSize;
        
        transform.localScale = Vector3.one * scaleFactor * 70f;
    }
}
