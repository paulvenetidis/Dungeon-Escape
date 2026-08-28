using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public Transform spawnPoint;

    public Transform[] patrolPoints;
    private int currentPatrolPoint = 0;

    private GameManager gameManager;
    private NavMeshAgent agent;
    private Animator animator;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        gameManager = FindFirstObjectByType<GameManager>();

        // Finds the Animator on the Skeleton child
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        NavMeshPath path = new NavMeshPath();

        NavMeshHit hit;

        bool playerIsOnNavMesh =
            NavMesh.SamplePosition(
                player.position,
                out hit,
                2f,
                NavMesh.AllAreas
            );

        bool canReachPlayer = false;

        if (playerIsOnNavMesh)
        {
            canReachPlayer =
                agent.CalculatePath(hit.position, path) &&
                path.status == NavMeshPathStatus.PathComplete;
        }

        if (canReachPlayer)
        {
            agent.SetDestination(hit.position);
        }
        else
        {
            Patrol();
        }

        // -------------------------
        // ANIMATION
        // -------------------------
        if (animator != null)
        {
            float movementSpeed = agent.velocity.magnitude;
            animator.SetFloat("Speed", movementSpeed);
        }
    }

    void Patrol()
    {
        if (patrolPoints.Length == 0)
            return;

        agent.SetDestination(patrolPoints[currentPatrolPoint].position);

        if (!agent.pathPending && agent.remainingDistance <= 0.5f)
        {
            currentPatrolPoint++;

            if (currentPatrolPoint >= patrolPoints.Length)
            {
                currentPatrolPoint = 0;
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameManager.ResetRound();
        }
    }

    public void Respawn()
    {
        agent.enabled = false;

        transform.position = spawnPoint.position;

        agent.enabled = true;

        currentPatrolPoint = 0;
    }
}