
using UnityEngine;
using UnityEngine.AI;

public class PennyMovement : MonoBehaviour
{
    public Transform location2;
    public Transform location3;

    private Animator animator;
    private NavMeshAgent agent;
    bool isWalking = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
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
            }
        }
    }

    public void MoveAfterTask(int completedStage)
    {
        Transform target = null;

        if (completedStage == 1)
        {
            target = location2;
        }
        else if (completedStage == 2)
        {
            target = location3;
        }

        if (target == null)
            return;

        isWalking = true;
        agent.isStopped = false;
        animator.SetBool("IsWalking", true);
        agent.SetDestination(target.position);
    }
}
