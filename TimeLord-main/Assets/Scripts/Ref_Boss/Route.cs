using UnityEngine;

public class Route : MonoBehaviour
{
    public Transform[] waypoints;
    
    // For visualization in Unity Editor
    void OnDrawGizmos()
    {
        if (waypoints.Length > 1)
        {
            for (int i = 0; i < waypoints.Length - 1; i++)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
            }
        }
    }
}