using UnityEngine;
using UnityEngine.AI;

public class AgentManager : MonoBehaviour
{
    GameObject[] agents;
    public Transform player;   
    public float distancing = 2f;

    void Start()
    {
        agents = GameObject.FindGameObjectsWithTag("AI");
    }

    void Update()
    {
        foreach (GameObject ai in agents)
        {
            NavMeshAgent agent = ai.GetComponent<NavMeshAgent>();
            if (agent != null && player != null)
            {
                agent.stoppingDistance = distancing;
                agent.SetDestination(player.position);
            }
        }
    }
}
