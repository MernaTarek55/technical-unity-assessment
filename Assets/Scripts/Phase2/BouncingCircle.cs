using UnityEngine;

public class BouncingCircle : MonoBehaviour
{
    [SerializeField] private float speed = 5f; 
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float pulseAmount = 0.2f;
    
    private Vector2 direction;
    private Camera cam;
    private Vector3 baseScale;
    private float radius;

    void Start()
    {
        cam = Camera.main;
        direction = new Vector2(1f, 1f).normalized;
        baseScale = transform.localScale;
    }

    void Update()
    {
        // 1. Movement
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
        
        // 2. Pulsing Animation
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = baseScale * pulse;

        // 3. Boundary Check (with dynamic radius)
        CheckBoundaries();
    }

    private void CheckBoundaries()
    {
        if (cam == null) return;

        // Dynamic radius based on current scale (assuming uniform scale)
        // We use the initial radius of the sprite (0.5 world units for a 1-unit sprite) 
        // multiplied by the current scale.
        // Assuming the scale is set in the inspector to represent the visual size.
        radius = transform.localScale.x * 0.5f;

        Vector3 pos = transform.position;
        float distance = Mathf.Abs(pos.z - cam.transform.position.z);
        
        Vector3 bottomLeft = cam.ViewportToWorldPoint(new Vector3(0, 0, distance));
        Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1, 1, distance));

        float minX = bottomLeft.x + radius;
        float maxX = topRight.x - radius;
        float minY = bottomLeft.y + radius;
        float maxY = topRight.y - radius;

        if (pos.x > maxX)
        {
            pos.x = maxX;
            direction.x = -Mathf.Abs(direction.x);
        }
        else if (pos.x < minX)
        {
            pos.x = minX;
            direction.x = Mathf.Abs(direction.x);
        }

        if (pos.y > maxY)
        {
            pos.y = maxY;
            direction.y = -Mathf.Abs(direction.y);
        }
        else if (pos.y < minY)
        {
            pos.y = minY;
            direction.y = Mathf.Abs(direction.y);
        }

        transform.position = pos;
    }

    private void OnDrawGizmos()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        float currentRadius = transform.localScale.x * 0.5f;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, currentRadius);

        float distance = Mathf.Abs(transform.position.z - cam.transform.position.z);
        Vector3 bottomLeft = cam.ViewportToWorldPoint(new Vector3(0, 0, distance));
        Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1, 1, distance));
        
        Gizmos.color = Color.red;
        Vector3 center = (bottomLeft + topRight) * 0.5f;
        Vector3 size = topRight - bottomLeft;
        size.z = 0.1f;
        Gizmos.DrawWireCube(center, size);
    }
}
