
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class FollowTarget : MonoBehaviour
{
    // AI states
    private enum AIState
    {
        Patrol,
        Chase
    }

    [Header("AI State")]
    [SerializeField] private AIState currentState = AIState.Patrol;

    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Patrol")]
    [SerializeField] private Transform[] patrolPoints;
    private int currentPatrolIndex = 0;

    [Header("Vision")]
    [SerializeField] private float viewDistance = 10f;
    [SerializeField] private float viewAngle = 90f;
    [SerializeField] private LayerMask obstacleMask;

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (patrolPoints.Length > 0)
        {
            agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        }
    }

    void Update()
    {
        // Check whether the AI can see the player
        bool canSeePlayer = CanSeeTarget();

        // Change states depending on visibility
        if (canSeePlayer)
        {
            currentState = AIState.Chase;
        }
        else
        {
            currentState = AIState.Patrol;
        }

        // Execute the current state
        switch (currentState)
        {
            case AIState.Patrol:
                Patrol();
                break;

            case AIState.Chase:
                Chase();
                break;
        }
    }

    // PATROL STATE
    void Patrol()
    {
        if (patrolPoints.Length == 0)
            return;

        // Move to the current patrol point
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            // Move to the next patrol point
            currentPatrolIndex++;

            if (currentPatrolIndex >= patrolPoints.Length)
            {
                currentPatrolIndex = 0;
            }

            agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        }
    }

    // CHASE STATE
    void Chase()
    {
        if (target != null)
        {
            agent.SetDestination(target.position);
        }
    }

    // VISION CONE
    bool CanSeeTarget()
    {
        if (target == null)
            return false;

        // Check distance
        Vector3 directionToTarget = target.position - transform.position;

        if (directionToTarget.magnitude > viewDistance)
            return false;

        // Check viewing angle
        float angle = Vector3.Angle(
            transform.forward,
            directionToTarget
        );

        if (angle > viewAngle / 2f)
            return false;

        // Check line of sight using Raycast
        if (Physics.Raycast(
            transform.position,
            directionToTarget.normalized,
            directionToTarget.magnitude,
            obstacleMask
        ))
        {
            return false;
        }

        return true;
    }
}
