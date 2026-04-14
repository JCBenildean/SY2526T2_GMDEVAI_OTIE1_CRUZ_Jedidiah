using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AIControl : MonoBehaviour
{
    GameObject[] goalLocations;
    NavMeshAgent agent;
    Animator animator;
    float speedMultiplier;
    float fleeDetRadius = 25.0f;
    float flockDetRadius = 50.0f;

    float fleeRadius = 20.0f;
    float flockRadius = 10.0f;

    float runningSpeed = 10.0f;
    float angularSpeed = 500.0f;

    void Start()
    {
        goalLocations = GameObject.FindGameObjectsWithTag("goal");
        agent = this.GetComponent<NavMeshAgent>();
        animator = this.GetComponent<Animator>();

        agent.SetDestination(goalLocations[Random.Range(0, goalLocations.Length)].transform.position);
        animator.SetFloat("wOffset", Random.Range(0, 1));
        ResetAgent();
    }

    void Update()
    {
        if (agent.remainingDistance < 1)
        {
            ResetAgent();
            agent.SetDestination(goalLocations[Random.Range(0, goalLocations.Length)].transform.position);
        }
    }

    void ResetAgent()
    {
        speedMultiplier = Random.Range(0.1f, 1.5f);
        agent.speed = 2 * speedMultiplier;
        agent.angularSpeed = 120;
        animator.SetFloat("speedMultiplier", speedMultiplier);
        animator.SetTrigger("isWalking");
        agent.ResetPath();
    }

    void SetAgentRun(NavMeshPath path)
    {
        agent.SetDestination(path.corners[path.corners.Length - 1]);
        animator.SetTrigger("isRunning");
        agent.speed = runningSpeed;
        agent.angularSpeed = angularSpeed;
    }

    public void DetectNewMonster(Vector3 location)
    {
        if (Vector3.Distance(location, this.transform.position) < fleeDetRadius)
        {
            Vector3 fleeDirection = (this.transform.position - location).normalized;
            Vector3 newGoal = this.transform.position + fleeDirection * fleeRadius;

            NavMeshPath path = new NavMeshPath();
            agent.CalculatePath(newGoal, path);

            if (path.status != NavMeshPathStatus.PathInvalid)
            {
                SetAgentRun(path);
            }
        }
    }

    public void DetectNewCelebrity(Vector3 location)
    {
        if (Vector3.Distance(location, this.transform.position) < flockDetRadius)
        {
            Vector3 flockDirection = (location - this.transform.position).normalized;
            Vector3 newGoal = this.transform.position + flockDirection * flockRadius;

            NavMeshPath path = new NavMeshPath();
            agent.CalculatePath(newGoal, path);

            if (path.status != NavMeshPathStatus.PathInvalid)
            {
                SetAgentRun(path);
            }
        }
    }
}
