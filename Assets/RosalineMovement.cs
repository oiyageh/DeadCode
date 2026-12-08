
using UnityEngine;
using UnityEngine.AI;
using Yarn.Unity;

public class RosalineMovement : MonoBehaviour
{
    public Transform destination;

    private NavMeshAgent agent;
    private Animator animator;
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
            float distance = Vector3.Distance(transform.position, destination.position);

            if (distance < 1f)
            {
                isWalking = false;
                gameObject.SetActive(false);
            }
        }
    }

    [YarnCommand("rosaline_walk")]
      public void RosalineWalk()
    {
        isWalking = true;
        animator.SetBool("IsWalking", true);
        agent.SetDestination(destination.position);
    }
}
