
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class GhostAI : MonoBehaviour
{
    [Header("Ghost Settings")]
    public NavMeshAgent agent;
    public float hauntDuration = 10f;
    public float wanderRadius = 10f;

    [Header("Obstacle Avoidance")]
    public float stuckCheckTime = 2f;
    public float stuckDistance = 0.2f;

    [Header("Fade Settings")]
    public Renderer ghostRenderer;
    public float fadeSpeed = 2f;
    public float visibleAlpha = 1f;
    public float invisibleAlpha = 0f;

    private Material ghostMaterial;
    private float currentAlpha = 1f;
    private float targetAlpha = 1f;


    private float stuckTimer;
    private Vector3 lastPosition;

    [Header("Floating Settings")]
    public float floatHeight = 0.5f;
    public float floatSpeed = 2f;

    private float startingY;

    [Header("Haunting Targets")]
    public HauntedProblem[] targets;

    [Header("Difficulty / Intensity")]
    public float timeToReachMaxIntensity = 600f; // 10 minutes???

    [Range(0f, 1f)]
    public float currentIntensity = 0f;

    [Header("Ghost Speed")]
    public float startingSpeed = 2f;
    public float maximumSpeed = 6f;

    [Header("Haunting Frequency")]
    public float startingCooldown = 12f;
    public float minimumCooldown = 3f;

    private float gameTime;
    private float nextHauntTime;

    private HauntedProblem currentTarget;

    private enum GhostState
    {
        ChoosingTarget,
        MovingToTarget,
        Haunting,
        MovingAway
    }

    private GhostState currentState;

    private float hauntTimer;

    // =====================================
    // START
    // =====================================

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (agent == null)
        {
            Debug.LogError("Ghost needs a NavMeshAgent!");
            return;
        }

        agent.speed = startingSpeed;

        // Improve obstacle avoidance
        agent.obstacleAvoidanceType =
            ObstacleAvoidanceType.HighQualityObstacleAvoidance;

        agent.autoRepath = true;

        agent.isStopped = false;

        lastPosition = transform.position;
        if (ghostRenderer != null)
        {
            ghostMaterial = ghostRenderer.material;
            currentAlpha = visibleAlpha;
            targetAlpha = visibleAlpha;

            SetGhostAlpha(currentAlpha);
        }
    }


    void Update()
    {
        UpdateIntensity();

        HandleFloating();

        HandleFade();

        if (!agent.isActiveAndEnabled || !agent.isOnNavMesh)
            return;

        CheckForObstacles();

        switch (currentState)
        {
            case GhostState.ChoosingTarget:
                ChooseRandomTarget();
                break;

            case GhostState.MovingToTarget:
                CheckTargetArrival();
                break;

            case GhostState.Haunting:
                HauntTarget();
                break;

            case GhostState.MovingAway:
                CheckWanderArrival();
                break;
        }
    }

    // =====================================
    // CHOOSE RANDOM TARGET
    // =====================================

    void ChooseRandomTarget()
    {
        if (Time.time < nextHauntTime)
            return;

        List<HauntedProblem> availableTargets =
            new List<HauntedProblem>();

        foreach (HauntedProblem target in targets)
        {
            if (target != null && !target.IsHaunted)
            {
                availableTargets.Add(target);
            }
        }

        // Wait if all objects are already haunted.
        if (availableTargets.Count == 0)
        {
            currentTarget = null;
            return;
        }

        // Pick a random object.
        int randomIndex = Random.Range(
            0,
            availableTargets.Count
        );

        currentTarget = availableTargets[randomIndex];

        // Find the destination.
        Vector3 destination = currentTarget.transform.position;

        // Move toward the object.
        agent.isStopped = false;

        FadeIn();

        if (agent.SetDestination(destination))
        {
            currentState = GhostState.MovingToTarget;

            Debug.Log(
                "Ghost chose: " + currentTarget.gameObject.name
            );
        }
        else
        {
            currentTarget = null;
        }
    }

    // =====================================
    // CHECK ARRIVAL
    // =====================================

    void CheckTargetArrival()
    {
        if (currentTarget == null)
        {
            currentState = GhostState.ChoosingTarget;
            return;
        }

        if (!agent.pathPending &&
            agent.hasPath &&
            agent.remainingDistance <= agent.stoppingDistance + 0.2f)
        {
            if (!currentTarget.IsHaunted)
            {
                agent.isStopped = true;

                // Start the haunting.
                currentTarget.StartHaunting();

                hauntTimer = hauntDuration;

                currentState = GhostState.Haunting;
            }
            else
            {
                currentTarget = null;
                currentState = GhostState.ChoosingTarget;
            }
        }
    }

    // =====================================
    // HAUNT TARGET
    // =====================================

    void HauntTarget()
    {
        hauntTimer -= Time.deltaTime;

        // Leave after haunting for the set duration.
        if (hauntTimer <= 0)
        {
            FadeOut();
            currentTarget = null;

            float currentCooldown = Mathf.Lerp(
              startingCooldown,
              minimumCooldown,
              currentIntensity);

            nextHauntTime = Time.time + currentCooldown;

            MoveAway();
        }
    }

    // =====================================
    // MOVE AWAY
    // =====================================

    void MoveAway()
    {
        Vector3 randomDirection =
            Random.insideUnitSphere * wanderRadius;

        randomDirection += transform.position;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(
            randomDirection,
            out hit,
            wanderRadius,
            NavMesh.AllAreas))
        {
            agent.isStopped = false;

            agent.SetDestination(hit.position);

            currentState = GhostState.MovingAway;
        }
        else
        {
            currentState = GhostState.ChoosingTarget;
        }
    }

    // =====================================
    // CHECK WANDER ARRIVAL
    // =====================================

    void CheckWanderArrival()
    {
        if (!agent.pathPending &&
            agent.hasPath &&
            agent.remainingDistance <= agent.stoppingDistance + 0.2f)
        {
            currentState = GhostState.ChoosingTarget;
        }
    }

    void HandleFloating()
    {
        float newY = startingY +
            Mathf.Sin(Time.time * floatSpeed) * floatHeight;

        Vector3 position = transform.position;

        position.y = newY;

        transform.position = position;
    }

    void UpdateIntensity()
    {
        // Track how long the player has been playing
        gameTime += Time.deltaTime;

        // Gradually increase intensity from 0 to 1
        currentIntensity = Mathf.Clamp01(
            gameTime / timeToReachMaxIntensity
        );

        // Make the ghost move faster over time
        agent.speed = Mathf.Lerp(
            startingSpeed,
            maximumSpeed,
            currentIntensity
        );
    }

    void CheckForObstacles()
    {
        // Only check while moving
        if (agent.isStopped || !agent.hasPath)
            return;

        stuckTimer += Time.deltaTime;

        // Check every few seconds
        if (stuckTimer >= stuckCheckTime)
        {
            float distanceMoved = Vector3.Distance(
                transform.position,
                lastPosition
            );

            // Only recalculate if the ghost is stuck
            if (distanceMoved < stuckDistance)
            {
                Debug.Log("Ghost is stuck! Finding another path.");

                if (currentState == GhostState.MovingToTarget &&
                    currentTarget != null)
                {
                    agent.SetDestination(
                        currentTarget.transform.position
                    );
                }
                else if (currentState == GhostState.MovingAway)
                {
                    MoveAway();
                }
            }

            lastPosition = transform.position;
            stuckTimer = 0f;
        }
    }

    void HandleFade()
    {
        if (ghostMaterial == null)
            return;

        currentAlpha = Mathf.MoveTowards(
            currentAlpha,
            targetAlpha,
            fadeSpeed * Time.deltaTime
        );

        SetGhostAlpha(currentAlpha);
    }

    void SetGhostAlpha(float alpha)
    {
        if (ghostMaterial == null)
            return;

        Color color = ghostMaterial.color;
        color.a = alpha;
        ghostMaterial.color = color;
    }

    void FadeOut()
    {
        targetAlpha = invisibleAlpha;
    }

    void FadeIn()
    {
        targetAlpha = visibleAlpha;
    }
}
