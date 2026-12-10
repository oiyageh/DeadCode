
using UnityEngine;
using UnityEngine.AI;

public class NPCEntryMovement : MonoBehaviour
{
    public Transform entryPoint;
    public Transform destination;
    public float walkingSpeed = 3.5f;

    private Animator animator;
    private NavMeshAgent agent;
    private NPCManager npcManager;

    private bool isWalking = false;
    private bool returning = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        npcManager = FindFirstObjectByType<NPCManager>();

        agent.speed = walkingSpeed;
    }

    void Update()
    {
        if (isWalking)
        {
            if (!agent.pathPending && agent.hasPath &&
                agent.remainingDistance <= agent.stoppingDistance + 0.5f)
            {
                isWalking = false;
                animator.SetBool("IsWalking", false);
                agent.isStopped = true;
                agent.ResetPath();

                if (returning)
                {
                    gameObject.SetActive(false);
                }
                else
                {
                    npcManager.NPCArrived(gameObject);
                }
            }
        }
    }

    public void WalkToDestination()
    {
        returning = false;

        if (!agent.isOnNavMesh)
        {
            Debug.LogError(gameObject.name + " is not on the navmesh");
            return;
        }

        isWalking = true;
        agent.speed = walkingSpeed;
        agent.isStopped = false;
        animator.SetBool("IsWalking", true);
        agent.SetDestination(destination.position);
    }

    public void ReturnToEntry()
    {
        returning = true;

        if (!agent.isOnNavMesh)
        {
            Debug.LogError(gameObject.name + " is not on the navmesh");
            return;
        }

        isWalking = true;
        agent.speed = walkingSpeed;
        agent.isStopped = false;
        animator.SetBool("IsWalking", true);
        agent.SetDestination(entryPoint.position);
    }
}
