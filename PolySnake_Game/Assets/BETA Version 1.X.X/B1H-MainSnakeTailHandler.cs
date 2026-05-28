using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Manages tail growth, position/rotation history buffers, and placement interpolation
/// for tail segments behind the snake head.
/// </summary>
public class MainSnakeTailHandler : MonoBehaviour
{
    [Tooltip("The prefab spawned for each tail segment.")]
    public GameObject tailPrefab;

    [Tooltip("Target distance to maintain between adjacent tail segments.")]
    public float tailGap = 1.2f;

    // Buffers tracking history of the head's position and rotation
    private List<Vector3> positionHistory = new List<Vector3>();
    private List<Quaternion> rotationHistory = new List<Quaternion>();

    private List<Rigidbody> snakeBody = new List<Rigidbody>();
    private List<GameObject> tailPieces = new List<GameObject>();

    void Awake()
    {
        // Add the head's Rigidbody as the root element of the snake body structure
        snakeBody.Add(GetComponent<Rigidbody>());
    }

    void FixedUpdate()
    {
        // Insert current head transform into history lists
        positionHistory.Insert(0, transform.position);
        rotationHistory.Insert(0, transform.rotation);

        float distanceTracker = 0f;
        int historyIndex = 0;

        // Iterate through all spawned tail segments to position them along the path history
        for (int i = 0; i < tailPieces.Count; i++)
        {
            // Traverse history records until we cover the gap distance between segments
            while (historyIndex < positionHistory.Count - 1 && distanceTracker < tailGap)
            {
                distanceTracker += Vector3.Distance(positionHistory[historyIndex], positionHistory[historyIndex + 1]);
                historyIndex++;
            }

            // Snap the tail piece to the corresponding history frame
            tailPieces[i].transform.position = positionHistory[historyIndex];
            tailPieces[i].transform.rotation = rotationHistory[historyIndex];

            // Reset tracker for the next tail piece
            distanceTracker = 0f;
        }

        // Clean up redundant coordinates in the history buffer to conserve memory
        if (positionHistory.Count > 0 && historyIndex < positionHistory.Count - 1)
        {
            int buffer = 10;
            if (positionHistory.Count > historyIndex + buffer)
            {
                positionHistory.RemoveRange(historyIndex + buffer, positionHistory.Count - (historyIndex + buffer));
                rotationHistory.RemoveRange(historyIndex + buffer, rotationHistory.Count - (historyIndex + buffer));
            }
        }
    }

    public void Grow()
    {
        Vector3 spawnPos;
        Quaternion spawnRot;

        // Determine spawn location at the oldest point in the current path history
        if (positionHistory.Count > 0)
        {
            spawnPos = positionHistory[positionHistory.Count - 1];
            spawnRot = rotationHistory[rotationHistory.Count - 1];
        }
        else
        {
            spawnPos = transform.position;
            spawnRot = transform.rotation;
        }

        // Spawn and register the new tail piece
        GameObject newTail = Instantiate(tailPrefab, spawnPos, spawnRot);
        tailPieces.Add(newTail);

        // Update score
        if (MainScoreManager.Instance != null)
            MainScoreManager.Instance.AddScore(1);
    }

    [Header("Performance Test")]
    [Tooltip("Check this box to automatically grow the snake over time.")]
    public bool autoGrowTest = false;
    
    [Tooltip("How many seconds between each automatic growth.")]
    public float growInterval = 1f;

    private float growTimer = 0f;
    
    void Update()
    {
        // Periodic auto-grow triggers for debug testing
        if (autoGrowTest)
        {
            growTimer += Time.deltaTime;

            if (growTimer >= growInterval)
            {
                Grow();          
                growTimer = 0f;  
            }
        }
    }

    public bool IsSelfCollision(GameObject hitObject)
    {
        if (!tailPieces.Contains(hitObject)) return false;

        // Ignore collisions with the first 3 segments to prevent false triggers during tight turns
        for (int i = 0; i < Mathf.Min(3, tailPieces.Count); i++)
        {
            if (hitObject == tailPieces[i]) return false;
        }

        return true;
    }

    public int GetTailCount()
    {
        return tailPieces.Count;
    }
}
