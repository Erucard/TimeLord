
using UnityEngine;

public class WaypointFollower : MonoBehaviour
{
    public Route route;
    public float speed = 5f;
    public float stop = 0f;

    private int currentWaypointIndex = 0;
    private bool isMoving = true; // Indicates whether the object is currently moving

    public bool endGame;

    public float rotationOffset;
    void Update()
    {
        if (route.waypoints.Length == 0)
            return;

        if (isMoving)
        {
            Vector3 targetPosition = route.waypoints[currentWaypointIndex].position;

            // Move towards the current waypoint
            Vector3 oldPosition = transform.position;
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

            // Compute direction of movement
            Vector3 direction = targetPosition - transform.position;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0f, 0f, angle + rotationOffset), .2f);

            // Check if the object has reached the current waypoint
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                if (endGame)
                {
                    currentWaypointIndex = 4;
                }

                // Move to the next waypoint
                currentWaypointIndex = (currentWaypointIndex + 1) % route.waypoints.Length;
            }
        }
    }

}