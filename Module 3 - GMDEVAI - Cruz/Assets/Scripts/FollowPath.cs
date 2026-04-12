using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPath : MonoBehaviour
{
    Transform goal;
    float speed = 5.0f;
    float accuracy = 1.0f;
    float rotSpeed = 2.0f;
    public GameObject wpManager;
    GameObject[] wps;
    GameObject currentNode;
    int currentWaypointIndex = 0;
    Graph graph;

    private List<GameObject> path = new List<GameObject>();

    void Start()
    {
        wps = wpManager.GetComponent<WaypointManager>().waypoints;
        graph = wpManager.GetComponent<WaypointManager>().graph;
        currentNode = wps[0];
    }

    void LateUpdate()
    {
        if (path == null || path.Count == 0 || currentWaypointIndex == path.Count)
            return;

        currentNode = path[currentWaypointIndex];

        if (Vector3.Distance(path[currentWaypointIndex].transform.position, transform.position) < accuracy)
            currentWaypointIndex++;

        if (currentWaypointIndex < path.Count)
        {
            goal = path[currentWaypointIndex].transform;
            Vector3 lookAtGoal = new Vector3(goal.position.x,
                                            transform.position.y,
                                            goal.position.z);

            Vector3 direction = lookAtGoal - this.transform.position;
            this.transform.rotation = Quaternion.Slerp(this.transform.rotation,
                                                       Quaternion.LookRotation(direction),
                                                       Time.deltaTime * rotSpeed);
            this.transform.Translate(0, 0, speed * Time.deltaTime);
        }
    }

    public void GoToHelipad()
    {
        path = graph.AStarList(currentNode, wps[0]);
        currentWaypointIndex = 0;
    }

    public void GoToRuins()
    {
        path = graph.AStarList(currentNode, wps[6]);
        currentWaypointIndex = 0;
    }

    public void GoToFactory()
    {
        path = graph.AStarList(currentNode, wps[7]);
        currentWaypointIndex = 0;
    }

    public void GoToTwinMountains()
    {
        path = graph.AStarList(currentNode, wps[11]);
        currentWaypointIndex = 0;
    }

    public void GoToBarracks()
    {
        path = graph.AStarList(currentNode, wps[12]);
        currentWaypointIndex = 0;
    }

    public void GoToCommandCenter()
    {
        path = graph.AStarList(currentNode, wps[17]);
        currentWaypointIndex = 0;
    }

    public void GoToOilRefinery()
    {
        path = graph.AStarList(currentNode, wps[4]);
        currentWaypointIndex = 0;
    }

    public void GoToTankers()
    {
        path = graph.AStarList(currentNode, wps[15]);
        currentWaypointIndex = 0;
    }

    public void GoToRadar()
    {
        path = graph.AStarList(currentNode, wps[16]);
        currentWaypointIndex = 0;
    }

    public void GoToCommandPost()
    {
        path = graph.AStarList(currentNode, wps[14]);
        currentWaypointIndex = 0;
    }

    public void GoToMiddle()
    {
        path = graph.AStarList(currentNode, wps[3]);
        currentWaypointIndex = 0;
    }


}
