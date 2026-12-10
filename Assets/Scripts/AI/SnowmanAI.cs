using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class SnowmanAI : MonoBehaviour
{
    private enum SnowmanState
    {
        Idle,
        Wander,
        Chase,
        Attack
    }

    [Header("Idle Settings")]
    [SerializeField] private float minIdleTime = 2f;
    [SerializeField] private float maxIdleTime = 5f;

    [Header("Wander Settings")]
    [SerializeField] private float wanderSpeed = 1.5f;
    [SerializeField] private float wanderDistance = 8f;
    [SerializeField] private float minWanderTime = 3f;
    [SerializeField] private float maxWanderTime = 6f;

    [Header("Chase Settings")]
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float detectionRadius = 15f;
    [SerializeField] private float loseRadius = 25f;
    [SerializeField] private float chaseUpdateInterval = 0.3f;

    [Header("Attack Settings")]
    [SerializeField] private float attackRange = 10f;
    [SerializeField] private float attackCooldown = 2.5f;
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float rotationSpeed = 8f;
    
    [Header("Detection Settings")]
    [SerializeField] private Transform eyePoint;
    [SerializeField] private LayerMask sightLayers;
    
    [SerializeField] private Transform player;
    private CharacterController playerController;

    private NavMeshAgent agent;
    private SnowmanState currentState;
    private float stateTimer;
    private float attackTimer;
    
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
        playerController = player.GetComponent<CharacterController>();

        ChangeState(SnowmanState.Idle);
    }
    private void Update()
    {
        if (player == null || !agent.isOnNavMesh)
            return;
        float distance = Vector3.Distance(player.position, transform.position);
        if ((currentState == SnowmanState.Idle || currentState == SnowmanState.Wander) && distance <= detectionRadius && CanSeePlayer())
        {
            ChangeState(SnowmanState.Chase);
        }

        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
        }
        switch (currentState)
        {
            case SnowmanState.Idle:
                UpdateIdle();
                break;

            case SnowmanState.Wander:
                UpdateWander();
                break;
            
            case SnowmanState.Chase:
                UpdateChase();
                break;

            case SnowmanState.Attack:
                UpdateAttack();
                break;
        }
    }
    private void ChangeState(SnowmanState newState)
    {
        Debug.Log($"{gameObject.name}: {currentState} -> {newState}");
        currentState = newState;
        
        switch (currentState)
        {
            case SnowmanState.Idle:
                EnterIdle();
                break;

            case SnowmanState.Wander:
                EnterWander();
                break;
            
            case SnowmanState.Chase:
                EnterChase();
                break;

            case SnowmanState.Attack:
                EnterAttack();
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
            ChangeState(SnowmanState.Wander);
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
            ChangeState(SnowmanState.Idle);
        }
    }
    private void UpdateWander()
    {
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f || (!agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance))
        {
            ChangeState(SnowmanState.Idle);
        }
    }

    private void EnterChase()
    {
        agent.isStopped = false;
        agent.speed = chaseSpeed;
        stateTimer = chaseUpdateInterval;
        agent.SetDestination(player.position);
    }

    private void UpdateChase()
    {
        float distance = Vector3.Distance(player.position, transform.position);
        if (distance > loseRadius)
        {
            ChangeState(SnowmanState.Idle);
            return;
        }

        if (distance <= attackRange && CanSeePlayer())
        {
            ChangeState(SnowmanState.Attack);
            return;
        }
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f)
        {
            stateTimer = chaseUpdateInterval;
            agent.SetDestination(player.position);
        }
    }

    private void EnterAttack()
    {
        agent.isStopped = true;
        agent.ResetPath();
    }

    private void UpdateAttack()
    {
        float distance = Vector3.Distance(player.position, transform.position);
        if (distance > loseRadius)
        {
            ChangeState(SnowmanState.Idle);
            return;
        }
        else if (distance > attackRange || !CanSeePlayer())
        {
            ChangeState(SnowmanState.Chase);
            return;
        }
        RotateTowardsPlayer();
        if (attackTimer <= 0f)
        {
            ThrowSnowball();
            attackTimer = attackCooldown;
        }
    }

    private bool CanSeePlayer()
    {
        Vector3 targetPosition = GetPlayerTargetPosition();
        Vector3 direction = targetPosition - eyePoint.position;
        float distance = direction.magnitude;

        bool ray = Physics.Raycast(eyePoint.position, direction.normalized, out RaycastHit hit, distance,sightLayers, QueryTriggerInteraction.Ignore);
        Debug.DrawLine(
            eyePoint.position,
            targetPosition,
            ray && hit.transform.IsChildOf(player)
                ? Color.green
                : Color.red);

        if (ray)
        {
            Debug.Log($"Snowman sees: {hit.collider.gameObject.name}");
        }
        else
        {
            Debug.Log("Snowman sees nothing");
        }
        return ray && hit.transform.IsChildOf(player);
    }

    private void RotateTowardsPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.magnitude < 0.1f)
        {
            return;
        }
        
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
    
    private void ThrowSnowball()
    {
        Vector3 targetPosition = GetPlayerTargetPosition();
        Vector3 direction = targetPosition - firePoint.position;
        Projectile projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.LookRotation(direction));
        projectile.Initialize(gameObject,direction);
    }
    private Vector3 GetPlayerTargetPosition()
    {
        return playerController.bounds.center;
    }
    
}