using UnityEngine;
using DG.Tweening;

/// <summary>
/// Handles the pulsing animation logic.
/// Strictly focused on Animation (SRP).
/// Can be reused on any object.
/// </summary>
public class CirclePulsing : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float pulseDuration = 0.5f;
    [SerializeField] private float pulseScaleMultiplier = 1.2f; 
    
    void Start()
    {
        // Start Pulsing Animation (Loop PingPong)
        Vector3 baseScale = transform.localScale;
        
        transform.DOScale(baseScale * pulseScaleMultiplier, pulseDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
}
