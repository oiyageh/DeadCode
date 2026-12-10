using UnityEngine;
using UnityEngine.AI;

public class NPCRotation : MonoBehaviour
{
    public Transform player;
    public float detectionRadius = 5f;

    public float turnSpeed = 5f;
    public bool lockYAxis = true;

    public bool isWalking = false;
    public float moveThreshold = 0.1f;

    private Quaternion initialRotation;
    private NavMeshAgent agent;
    private Rigidbody rb;

    void Start()
    {
        initialRotation = transform.rotation;
        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }
    }

    void LateUpdate()
    {
        if (player == null) return;

        bool currentlyMoving = isWalking;

        if (agent != null && agent.velocity.sqrMagnitude > moveThreshold * moveThreshold)
        {
            currentlyMoving = true;
        }
        else if (rb != null && rb.linearVelocity.sqrMagnitude > moveThreshold * moveThreshold)
        {
            currentlyMoving = true;
        }

        if (currentlyMoving)
        {
            
            initialRotation = transform.rotation;
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= detectionRadius)
        {
            Vector3 direction = player.position - transform.position;
            if (lockYAxis) direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            }
        }
        else
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, initialRotation, turnSpeed * Time.deltaTime);
        }
    }


}
