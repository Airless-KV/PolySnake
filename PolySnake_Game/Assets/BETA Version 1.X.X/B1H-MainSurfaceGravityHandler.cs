using UnityEngine;

/// <summary>
/// Custom surface gravity handler that simulates gravity pulling towards the nearest ground.
/// Supports planet-like curvature (e.g., Spherical, Cube) by dynamically aligning the object's upright rotation
/// based on the surface normals hit by a starburst of raycasts.
/// </summary>
public class MainSurfaceGravityHandler : MonoBehaviour
{
    [Header("Performance Settings")]
    [Tooltip("How many rays to shoot. 1 = Down only (Fast). 5 = Down + Diagonals. 9 = Full Starburst (Heavy).")]
    [Range(1, 9)]
    public int activeRaycasts = 9;

    [Header("Gravity Settings")]
    public float gravityForce = 20f;
    public float rayLength = 3f;
    public LayerMask groundLayer;
    public bool alignUpright = true;

    public float maxAlignSpeed = 25f;
    public float minAlignSpeed = 2f;

    public bool showDebugRays = true;

    public float edgeWrapSpeed = 180f;
    private Rigidbody rb;

    private Vector3[] starburstDirections;

    void Start()
    {
        // Cache Rigidbody and disable Unity's standard gravity
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;

        // Initialize local-space directions for starburst ground detection raycasts
        starburstDirections = new Vector3[]
        {
            -Vector3.up,                                  // 1: Straight Down (Belly)
            (-Vector3.up + Vector3.forward).normalized,   // 2: Down-Forward
            (-Vector3.up - Vector3.forward).normalized,   // 3: Down-Backward
            (-Vector3.up + Vector3.right).normalized,     // 4: Down-Right
            (-Vector3.up - Vector3.right).normalized,     // 5: Down-Left
            Vector3.forward,                              // 6: Straight Forward (Nose)
            -Vector3.forward,                             // 7: Straight Backward (Tail)
            Vector3.right,                                // 8: Right
            -Vector3.right                                // 9: Left
        };
    }

    void FixedUpdate()
    {
        Vector3 bestNormal = Vector3.zero;
        bool hitFound = false;

        float closestDistance = Mathf.Infinity;

        // Run the configured number of raycasts to search for nearby surfaces
        for (int i = 0; i < activeRaycasts; i++)
        {
            Vector3 localDir = starburstDirections[i];

            Vector3 worldDir = transform.TransformDirection(localDir);

            if (showDebugRays)
            {
                Debug.DrawRay(transform.position, worldDir * rayLength, Color.green);
            }

            // Adjust ray distance to map scale if necessary
            float dynamicRayLength = Mathf.Max(rayLength, MainGameBootManager.CurrentMapSize);

            RaycastHit hit;
            if (Physics.Raycast(transform.position, worldDir, out hit, dynamicRayLength, groundLayer))
            {
                // Track the closest surface normal to align to
                if (hit.distance < closestDistance)
                {
                    closestDistance = hit.distance;
                    bestNormal = hit.normal;
                    hitFound = true;
                }
            }
        }

        if (hitFound)
        {
            // Apply gravity pulling down along the surface normal
            float dynamicGravity = gravityForce * 10f; 
            rb.AddForce(-bestNormal * dynamicGravity, ForceMode.Acceleration);

            // Re-align local UP direction with normal
            if (alignUpright)
            {
                float angleDifference = Vector3.Angle(transform.up, bestNormal);
                // Adjust interpolation speed depending on how far offset we are
                float currentAlignSpeed = Mathf.Lerp(minAlignSpeed, maxAlignSpeed, angleDifference / 45f);

                Quaternion targetRotation = Quaternion.FromToRotation(transform.up, bestNormal) * transform.rotation;
                rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, currentAlignSpeed * Time.fixedDeltaTime));
            }
        }
        else
        {
            // Recovery behavior if we fly off the map
            Vector3 recoveryDirection = Vector3.down; // Default for flat maps
            
            // For curved planet shapes, recovery direction is inwards towards the origin center (0,0,0)
            if (MainGameBootManager.CurrentMapName.Contains("Sphere") ||
                MainGameBootManager.CurrentMapName.Contains("Cube") ||
                MainGameBootManager.CurrentMapName.Contains("Capsule"))
            {
                recoveryDirection = (Vector3.zero - transform.position).normalized;
            }

            // Apply pull force towards recovery direction
            rb.AddForce(recoveryDirection * gravityForce * 2f, ForceMode.Acceleration);

            // Turn snake to face outward from recovery direction
            if (alignUpright)
            {
                Quaternion targetRotation = Quaternion.FromToRotation(transform.up, -recoveryDirection) * transform.rotation;
                rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, maxAlignSpeed * Time.fixedDeltaTime));
            }
        }
    }
}