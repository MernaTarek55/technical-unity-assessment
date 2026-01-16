using UnityEngine;

/// <summary>
/// Handles the bouncing movement logic within screen boundaries.
/// Strictly focused on Physics/Movement (SRP).
/// </summary>
public class CircleMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 5f; 
    
    private Vector2 direction;
    private Camera cam;
    private float radius;

    void Start()
    {
        cam = Camera.main;
        // Randomize direction: (X,Y) both random between -1 and 1, then normalized
        direction = Random.insideUnitCircle.normalized;
        
        // Ensure it's not moving too slowly in any axis (optional polish)
        if (Mathf.Abs(direction.x) < 0.3f) direction.x = Mathf.Sign(direction.x) * 0.3f;
        if (Mathf.Abs(direction.y) < 0.3f) direction.y = Mathf.Sign(direction.y) * 0.3f;
        direction = direction.normalized;
    }

    void Update()
    {
        // 1. Movement
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
        
        // 2. Boundary Check
        CheckBoundaries();
    }

    private void CheckBoundaries()
    {
        if (cam == null) return;

        // Dynamic radius based on current scale (allows external scripts to change scale)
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
