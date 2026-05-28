using UnityEngine;

/// <summary>
/// Manages apple collection collision detection, player growth triggers, 
/// eat sound effects, and randomizing the apple's position on 3D spherical planets or 2D flat maps.
/// </summary>
public class MainApple : MonoBehaviour
{
    public enum MapMode { Spherical3D, Flat2D }

    [Header("Map Settings")]
    [Tooltip("Choose whether this level is a 3D Planet or a 2D Flat Arena.")]
    public MapMode currentMapMode = MapMode.Spherical3D;
    
    [Tooltip("The ground physics layer to shoot raycasts against to place the apple on surfaces.")]
    public LayerMask groundLayer;
    
    [Tooltip("The center of the world layout, used as origin point for spawn calculations.")]
    public Transform geometryCenter;

    [Header("3D Spherical Settings")]
    [Tooltip("How far out into space to shoot the raycast back at the planet.")]
    public float orbitRadius = 200f;

    [Header("2D Flat Settings")]
    [Tooltip("The X and Z size of your flat map. The Apple will spawn within this box.")]
    public Vector2 flatMapSize = new Vector2(50f, 50f);
    
    [Tooltip("How high up in the sky the raycast should start from to find the floor.")]
    public float flatSkyHeight = 50f;

    private void OnTriggerEnter(Collider other)
    {
        // Check if the collider belongs to the snake head
        if (other.CompareTag("snakeHead_Player"))
        {
            if (other.TryGetComponent<MainSnakeTailHandler>(out var MainTailHandler))
            {
                // Grow the snake
                MainTailHandler.Grow();

                // Play eat sound effect
                if (MainSoundManager.Instance != null)
                {
                    MainSoundManager.Instance.PlaySFX("Eat");
                }

                // Relocate apple to a new random location on the map
                RandomizePosition();
            }
        }
    }

    public void RandomizePosition()
    {
        if (geometryCenter == null)
        {
            Debug.LogError("Apple script needs a Geometry Center assigned to know where to spawn!");
            return;
        }

        // Limit loop iterations to prevent infinite loops if no valid surface is hit
        int maxAttempts = 30;

        for (int i = 0; i < maxAttempts; i++)
        {
            Vector3 rayOrigin = Vector3.zero;
            Vector3 rayDirection = Vector3.zero;

            if (currentMapMode == MapMode.Spherical3D)
            {
                // Shoot inward from a random point on an outer shell sphere
                Vector3 randomDirection = Random.onUnitSphere;
                rayOrigin = geometryCenter.position + (randomDirection * orbitRadius);
                rayDirection = -randomDirection;
            }
            else if (currentMapMode == MapMode.Flat2D)
            {
                // Shoot straight down from a random spot in the sky box bounds
                float randomX = Random.Range(-flatMapSize.x / 2f, flatMapSize.x / 2f);
                float randomZ = Random.Range(-flatMapSize.y / 2f, flatMapSize.y / 2f);

                rayOrigin = geometryCenter.position + new Vector3(randomX, flatSkyHeight, randomZ);
                rayDirection = Vector3.down;
            }

            RaycastHit hit;
            // Raycast against the ground layer to determine surface intersection point
            if (Physics.Raycast(rayOrigin, rayDirection, out hit, orbitRadius * 2f, groundLayer))
            {
                // Hover the apple slightly above the terrain surface
                float appleOffset = 0.6f;
                transform.position = hit.point + (hit.normal * appleOffset);
                
                // Align apple's local UP direction with the hit surface normal
                transform.up = hit.normal;
                return;
            }
        }
        Debug.LogError("CRITICAL: Apple missed the map 30 times! Check your Ground Layer, Orbit Radius, or Flat Map Size.");
    }
}

