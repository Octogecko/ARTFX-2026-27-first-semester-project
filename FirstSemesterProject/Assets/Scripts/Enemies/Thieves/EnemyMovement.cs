using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Vector3[] waypoints;
    public int startingWaypoint;
    private int waypoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waypoint = startingWaypoint;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
