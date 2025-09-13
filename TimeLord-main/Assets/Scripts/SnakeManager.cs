using UnityEngine;
using System.Collections.Generic;

public class SnakeManager : MonoBehaviour
{
    [Header("Snake Parts")]
    public GameObject middleSegmentPrefab;
    public GameObject tailSegmentPrefab;

    [Header("Settings")]
    public int numberOfSegments = 5;
    public float segmentSpacing = 0.5f;
    public float followSpeed = 20f;

    public float rotationOffset;

    private List<Transform> segments = new List<Transform>();
    private List<Vector3> positionHistory = new List<Vector3>();

    void Start()
    {
        // Add the initial position a few times to start the history
        for (int i = 0; i < 100; i++)
        {
            positionHistory.Add(transform.position);
        }

        // Spawn body segments
        for (int i = 0; i < numberOfSegments - 1; i++)
        {
            GameObject segment = Instantiate(middleSegmentPrefab, transform.position, Quaternion.identity);
            segments.Add(segment.transform);
        }

        // Spawn tail
        GameObject tail = Instantiate(tailSegmentPrefab, transform.position, Quaternion.identity);
        segments.Add(tail.transform);
    }
    void Update()
    {
        // Add current head position to the history
        if (positionHistory.Count == 0 || Vector3.Distance(positionHistory[0], transform.position) > 0.01f)
        {
            positionHistory.Insert(0, transform.position);
        }

        for (int i = 0; i < segments.Count; i++)
        {
            float targetDistance = segmentSpacing * (i + 1);
            Vector3 targetPosition = GetPositionAtDistance(targetDistance);

            Transform segment = segments[i];

            // Move towards target position
            segment.position = Vector3.Lerp(segment.position, targetPosition, followSpeed * Time.deltaTime);

            // Rotate to face target
            Vector3 direction = targetPosition - segment.position;
            if (direction.sqrMagnitude > 0.001f)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                segment.rotation = Quaternion.Euler(0f, 0f, angle-rotationOffset);
            }
        }

        // Prune the history to keep it efficient
        if (positionHistory.Count > 1000)
        {
            positionHistory.RemoveAt(positionHistory.Count - 1);
        }
    }
    /// <summary>
    /// Finds the point in the history that is the specified distance from the head.
    /// </summary>
    private Vector3 GetPositionAtDistance(float distance)
    {
        float traveled = 0f;

        for (int i = 0; i < positionHistory.Count - 1; i++)
        {
            float segmentLength = Vector3.Distance(positionHistory[i], positionHistory[i + 1]);
            if (traveled + segmentLength >= distance)
            {
                float excess = distance - traveled;
                return Vector3.Lerp(positionHistory[i + 1], positionHistory[i], excess / segmentLength);
            }
            traveled += segmentLength;
        }

        // If we didn't find a match, return the last known position
        return positionHistory[positionHistory.Count - 1];
    }
}
