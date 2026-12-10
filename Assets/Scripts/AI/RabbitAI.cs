using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class RabbitAI : MonoBehaviour
{
    private enum RabbitState
    {
        Idle,
        Wander,
        Flee
    }

    [Header("Idle Settings")]
    [SerializeField] private float minIdleTime = 2f;
    [SerializeField] private float maxIdleTime = 5f;

    [Header("Wander Settings")]
    [SerializeField] private float wanderSpeed = 1.5f;
    [SerializeField] private float wanderDistance = 5f;
    [SerializeField] private float minWanderTime = 2f;
    [SerializeField] private float maxWanderTime = 4f;

    [Header("Flee Settings")]
    [SerializeField] private float fleeSpeed = 7f;
    [SerializeField] private float fearRadius = 6f;
    [SerializeField] private float safeRadius = 12f;
    [SerializeField] private float fleeDistance = 10f;
    [SerializeField] private float fleeUpdateInterval = 0.3f;
    
    private NavMeshAgent agent;

    [SerializeField] private Transform player;
    
    private RabbitState currentState;
    private float stateTimer;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }
    private void Start()
    {
        if (player != null && agent.isOnNavMesh)
        {
            Initialize(player);
        }
    }
    public void Initialize(Transform playerTransform)
    {
        player = playerTransform;
        ChangeState(RabbitState.Idle);
    }
    private void Update()
    {
        if (player == null || !agent.isOnNavMesh)
            return;
        
        float distance = Vector3.Distance(transform.position, player.position);
        if (currentState != RabbitState.Flee && distance <= fearRadius)
        {
            ChangeState(RabbitState.Flee);
        }
        switch (currentState)
        {
            case RabbitState.Idle:
                UpdateIdle();
                break;

            case RabbitState.Wander:
                UpdateWander();
                break;

            case RabbitState.Flee:
                UpdateFlee();
                break;
        }
    }
    private void ChangeState(RabbitState newState)
    {
        currentState = newState;

        switch (currentState)
        {
            case RabbitState.Idle:
                EnterIdle();
                break;

            case RabbitState.Wander:
                EnterWander();
                break;

            case RabbitState.Flee:
                EnterFlee();
                break;
        }
    }
    private void EnterIdle()
    {
        agent.isStopped = true;
        agent.ResetPath();
        stateTimer = Random.Range(minIdleTime, maxIdleTime);
    }

    private void UpdateIdle()
    {
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f)
        {
            ChangeState(RabbitState.Wander);
        }
    }
    private void EnterWander()
    {
        agent.isStopped = false;
        agent.speed = wanderSpeed;
        
        stateTimer =  Random.Range(minWanderTime, maxWanderTime);
        
        Vector2 randomOffset = Random.insideUnitCircle * wanderDistance;
        Vector3 targetPosition = transform.position + new Vector3(randomOffset.x, 0f, randomOffset.y);

        if (NavMesh.SamplePosition(targetPosition, out NavMeshHit hit, 2f, agent.areaMask))
        {
            agent.SetDestination(hit.position);
        }
        else
        {
            ChangeState(RabbitState.Idle);
        }
    }
    private void UpdateWander()
    {
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f || (!agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance))
        {
            ChangeState(RabbitState.Idle);
        }
    }
    
    private void EnterFlee()
    {
        agent.isStopped = false;
        agent.speed = fleeSpeed;
        stateTimer = fleeUpdateInterval;
        UpdateFleeDestination();
    }
    private void UpdateFlee()
    {
        float distance = Vector3.Distance(transform.position, player.position);
        if (distance >= safeRadius)
        {
            ChangeState(RabbitState.Idle);
            return;
        }
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f)
        {
            UpdateFleeDestination();
            stateTimer = fleeUpdateInterval;
        }
    }
    private void UpdateFleeDestination()
    {
        Vector3 fleeDirection = transform.position - player.position;
        fleeDirection.y = 0f;
        fleeDirection.Normalize();

        Vector3 targetPosition = transform.position +
                                 fleeDirection * fleeDistance;

        if (NavMesh.SamplePosition(targetPosition, out NavMeshHit hit,
                2f, agent.areaMask))
        {
            agent.SetDestination(hit.position);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, fearRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, safeRadius);
    }
}