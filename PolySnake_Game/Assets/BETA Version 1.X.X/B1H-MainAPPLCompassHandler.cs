using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Rotates an indicator (compass) towards the active apple in the scene.
/// Projects the target direction on the parent's up plane to rotate flatly relative to the surface gravity.
/// </summary>
public class MainAPPLCompassHandler : MonoBehaviour
{
    private Transform targetApple;
    
    [Tooltip("The speed at which the compass rotates toward the apple.")]
    public float rotationSpeed = 15f;
    
    [Tooltip("Optional Euler angle offsets for the compass's visual direction alignment.")]
    public Vector3 rotationOffset;

    void Update()
    {
        // If there's no target apple, attempt to locate it in the scene by its "AAPL" tag
        if (targetApple == null)
        {
            GameObject appleObj = GameObject.FindGameObjectWithTag("AAPL");
            if (appleObj != null)
            {
                targetApple = appleObj.transform;
            }
            else
            {
                return; // Wait until an apple is spawned
            }
        }

        // Calculate direction vector pointing from compass to apple
        Vector3 directionToApple = (targetApple.position - transform.position).normalized;

        // Project the target direction onto the 2D plane perpendicular to the parent's UP direction.
        // This ensures the compass rotates parallel to the current planet surface.
        Vector3 flatDirection = Vector3.ProjectOnPlane(directionToApple, transform.parent.up).normalized;

        if (flatDirection != Vector3.zero)
        {
            // Compute rotation facing the flat direction with the parent's up as the camera/surface normal
            Quaternion targetRotation = Quaternion.LookRotation(flatDirection, transform.parent.up);

            // Apply any calibration offsets
            Quaternion offsetRotation = targetRotation * Quaternion.Euler(rotationOffset);

            // Smoothly interpolate towards the target rotation over time
            transform.rotation = Quaternion.Slerp(transform.rotation, offsetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}
