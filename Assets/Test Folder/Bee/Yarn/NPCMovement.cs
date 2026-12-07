
using UnityEngine;
using UnityEngine.AI;

public class NPCMovement : MonoBehaviour
{
    public Transform destination;
    private Animator animator;
    private NavMeshAgent agent;
    bool isWalking = false;

    bool isIdle;

    void Start()
    {
        isIdle = true;
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (isWalking)
        {
            float distance = Vector3.Distance(transform.position, destination.position);

            if (distance < 1f)
            {
                isWalking = false;
                gameObject.SetActive(false);
            }
        }
    }

       public void StartWalking()
    {
        isIdle = false;
        isWalking = true;
        animator.SetBool("IsWalking", true);
        agent.SetDestination(destination.position);
    }
}

