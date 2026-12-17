using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class ThieveBehavior : MonoBehaviour
{
    [Header("Patrol Settings")]
    [SerializeField] private float movementSpeed = 2f;
    [SerializeField] private float patrolRadius = 5f;
    [SerializeField] private float patrolStepDistance = 3f;
    [SerializeField] private float minWaitTime = 1f;
    [SerializeField] private float maxWaitTime = 3f;
    [SerializeField] private float arrivalDistance = 0.1f;
    [SerializeField] private int maxAttempts = 20;

    [Header("Pathfinding")]
    private Pathfinding pathfinding;
    [SerializeField] private float waypointReachDistance = 0.15f;
    [SerializeField] private float pathRefreshInterval = 0.5f;

    private float nextPathRefresh;

    [Header("Wall Settings")]
    [SerializeField] private LayerMask walls;

    [Header("Animation Settings")]
    private Animator thiefAnimator;
    private SpriteRenderer thiefSprite;
    private Transform visionArc;

    [Header("Aggro Settings")]
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float maxAggroRange = 7f;
    [SerializeField] private float maxAttackRange = 1.5f;
    [SerializeField] private float chasePathUpdateInterval = 0.3f;
    [SerializeField] private float movingAggroRange = 5f;

    [Header("Attack Position Fallback")]
    [SerializeField] private float attackRangeStep = 0.1f;
    [SerializeField] private float attackRangeRetryInterval = 0.5f;
    [SerializeField] private int maxFailedAttackPositionAttempts = 3;

    [Header("Attack Settings")]
    [SerializeField] private BoxCollider2D attackHitbox;
    [SerializeField] private float attackCoolDown;
    [SerializeField] private float attackKnockBack;

    [Header("Stats")]
    [SerializeField] private float hp;
    [SerializeField] private float strength;


    private int failedAttackPositionAttempts;
    private float nextAttackPositionRetry;
    private float currentAttackRange;

    bool isChasing = false;

    private Transform playerTarget;
    private float nextChasePathUpdate;

    private Vector2 facingDirection = Vector2.down;
    private Rigidbody2D rb;
    private CapsuleCollider2D capsuleCollider;

    private Vector2 startingPosition;
    private Vector2 destination;

    private List<Vector2> currentPath;
    private int currentWaypoint;

    private bool isMoving;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();
    }

    private void Start()
    {
        startingPosition = rb.position;
        thiefAnimator = GetComponent<Animator>();
        thiefSprite = GetComponent<SpriteRenderer>();
        visionArc = transform.GetChild(1);
        pathfinding = GetComponentInChildren<Pathfinding>();

        if (pathfinding == null)
        {
            Debug.LogError("Pathfinding reference is missing!");
            enabled = false;
            return;
        }

        StartCoroutine(PatrolRoutine());
    }

    private void FixedUpdate()
    {
        if (isChasing)
        {
            ChasePlayer();
            return;
        }

        if (isMoving)
            MoveAlongPath(movementSpeed);
    }

    // =========================
    // PATROL
    // =========================

    private IEnumerator PatrolRoutine()
    {
        while (true)
        {
            isMoving = false;
            rb.linearVelocity = Vector2.zero;
            SetMovingAnimation(false);

            yield return new WaitForSeconds(
                Random.Range(minWaitTime, maxWaitTime)
            );
            if (isChasing)
                continue;

            if (!FindDestination())
                continue;

            isMoving = true;

            while (isMoving && !isChasing)
                yield return null;
        }
    }

    private bool FindDestination()
    {
        for (int i = 0; i < maxAttempts; i++)
        {
            Vector2 randomPoint =
                rb.position +
                Random.insideUnitCircle * patrolStepDistance;

            // Keep destination inside original patrol circle.
            if (Vector2.Distance(randomPoint, startingPosition) > patrolRadius)
                continue;

            // Check destination against actual thief capsule.
            Collider2D obstacle = Physics2D.OverlapCapsule(
                randomPoint + (Vector2)transform.TransformVector(capsuleCollider.offset),
                Vector2.Scale(capsuleCollider.size, transform.lossyScale),
                capsuleCollider.direction,
                rb.rotation,
                walls
            );

            if (obstacle != null)
                continue;

            // Calculate complete path.
            List<Vector2> path = pathfinding.FindPath(
                rb.position,
                randomPoint
            );

            if (path == null || path.Count == 0)
                continue;

            destination = randomPoint;
            currentPath = path;
            currentWaypoint = 0;

            Debug.Log(
                $"NEW DESTINATION: {destination} | " +
                $"PATH POINTS: {currentPath.Count}"
            );
            nextPathRefresh = Time.time + pathRefreshInterval;
            return true;
        }

        Debug.LogWarning("Could not find a valid patrol destination.");

        return false;
    }

    // =========================
    // PATH MOVEMENT
    // =========================

    private void RefreshPath()
    {
        currentPath = pathfinding.FindPath(
            rb.position,
            destination
        );

        currentWaypoint = 0;

        nextPathRefresh = Time.time + pathRefreshInterval;
    }

    private void MoveAlongPath(float speed)
    {
        // Only refresh paths during patrol.
        // ChasePlayer() manages its own path refresh.
        if (!isChasing && Time.time >= nextPathRefresh)
        {
            RefreshPath();

            if (currentPath == null || currentPath.Count == 0)
            {
                rb.linearVelocity = Vector2.zero;
                SetMovingAnimation(false);
                return;
            }
        }

        if (currentPath == null || currentPath.Count == 0)
        {
            StopMovement();
            return;
        }

        // Skip reached waypoints.
        while (currentWaypoint < currentPath.Count &&
               Vector2.Distance(
                   rb.position,
                   currentPath[currentWaypoint]
               ) <= waypointReachDistance)
        {
            currentWaypoint++;
        }

        // Path completed.
        if (currentWaypoint >= currentPath.Count)
        {
            StopMovement();
            return;
        }

        Vector2 target = currentPath[currentWaypoint];
        Vector2 direction = target - rb.position;

        if (direction.sqrMagnitude > 0.001f)
        {
            direction.Normalize();

            rb.linearVelocity = direction * speed;

            UpdateAnimation(direction);
            SetMovingAnimation(true);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;

        currentPath = null;
        currentWaypoint = 0;

        isMoving = false;

        SetMovingAnimation(false);
    }

    ///=========================
    /// AGGRO
    ///=========================

    public void StartChasing(Transform player)
    {
        if (player == null || isChasing)
            return;

        playerTarget = player;
        isChasing = true;

        // Cancel current patrol path.
        currentPath = null;
        currentWaypoint = 0;

        rb.linearVelocity = Vector2.zero;

        nextChasePathUpdate = 0f;

        SetMovingAnimation(false);

        Debug.Log("THIEF ENTERED CHASE STATE");
    }

    private void ChasePlayer()
    {
        if (playerTarget == null)
        {
            StopChasing();
            return;
        }

        float distanceFromThief = Vector2.Distance(
        rb.position,
        playerTarget.position
        );

        float distanceFromStart = Vector2.Distance(
            startingPosition,
            playerTarget.position
        );

        // Original range has absolute priority.
        if (distanceFromStart > maxAggroRange)
        {
            StopChasing();
            return;
        }

        // Moving range controls the active chase.
        if (distanceFromThief > movingAggroRange)
        {
            StopChasing();
            return;
        }

        // Already within attack distance.
        if (distanceFromThief <= maxAttackRange)
        {
            rb.linearVelocity = Vector2.zero;
            currentPath = null;
            currentWaypoint = 0;

            SetMovingAnimation(false);
            return;
        }

        // Calculate direction only once per path calculation.
        if (currentPath == null ||
            Time.time >= nextChasePathUpdate)
        {
            nextChasePathUpdate =
                Time.time + chasePathUpdateInterval;

            // Always retry the preferred attack distance first.
            currentAttackRange = maxAttackRange;

            Vector2 direction =
                (rb.position - (Vector2)playerTarget.position).normalized;

            // Start with the preferred attack distance.
            if (currentPath == null)
            {
                currentAttackRange = maxAttackRange;
                failedAttackPositionAttempts = 0;
            }

            bool foundPath = false;

            // Try progressively smaller distances.
            while (currentAttackRange >= 0f)
            {
                Vector2 attackPosition =
                    (Vector2)playerTarget.position +
                    direction * currentAttackRange;


                List<Vector2> newPath = pathfinding.FindPath(
                    rb.position,
                    attackPosition
                );

                if (newPath != null && newPath.Count > 0)
                {
                    currentPath = newPath;
                    currentWaypoint = 0;
                    foundPath = true;

                    Debug.Log(
                        $"CHASE PATH FOUND | Attack distance: {currentAttackRange:F1}"
                    );

                    break;
                }
                Debug.Log(
                $"FAILED AT RANGE: {currentAttackRange:F1}"
                );
                currentAttackRange -= attackRangeStep;
                currentAttackRange = Mathf.Max(0f, currentAttackRange);

                if (currentAttackRange <= 0.1f)
                {
                    // First try reaching the player's exact position.
                    List<Vector2> finalPath = pathfinding.FindPath(
                        rb.position,
                        (Vector2)playerTarget.position
                    );

                    if (finalPath == null || finalPath.Count == 0)
                    {
                        // If that fails, search around the player.
                        finalPath = FindFallbackAttackPath(
                            playerTarget.position
                        );
                    }

                    if (finalPath != null && finalPath.Count > 0)
                    {
                        currentPath = finalPath;
                        currentWaypoint = 0;
                        foundPath = true;
                    }

                    break;
                }
            }

            if (!foundPath)
            {
                failedAttackPositionAttempts++;

                currentPath = null;

                Debug.LogWarning(
                    $"NO CHASE PATH | Attempt: {failedAttackPositionAttempts}"
                );

                if (failedAttackPositionAttempts >= maxFailedAttackPositionAttempts)
                {
                    StopChasing();
                    return;
                }

                nextChasePathUpdate =
                    Time.time + attackRangeRetryInterval;

                return;
            }
        }

        if (currentPath != null && currentPath.Count > 0)
        {
            MoveAlongPath(chaseSpeed);
        }
    }

    private void StopChasing()
    {
        isChasing = false;
        playerTarget = null;

        currentPath = null;
        currentWaypoint = 0;

        rb.linearVelocity = Vector2.zero;

        isMoving = false;

        failedAttackPositionAttempts = 0;
        currentAttackRange = maxAttackRange;

        nextPathRefresh = 0f;

        SetMovingAnimation(false);

        Debug.Log("THIEF RETURNED TO PATROL");
    }

    private List<Vector2> FindFallbackAttackPath(Vector2 playerPosition)
    {
        float searchStep = 0.5f;
        int searchRadius = 3;

        // Search around player's position.
        for (int radius = 1; radius <= searchRadius; radius++)
        {
            for (int x = -radius; x <= radius; x++)
            {
                for (int y = -radius; y <= radius; y++)
                {
                    // Avoid repeating positions from inner nodes.
                    if (Mathf.Abs(x) != radius &&
                        Mathf.Abs(y) != radius)
                        continue;

                    Vector2 candidatePosition = playerPosition +
                        new Vector2(x, y) * searchStep;

                    List<Vector2> path = pathfinding.FindPath(
                        rb.position,
                        candidatePosition
                    );

                    if (path != null && path.Count > 0)
                    {
                        Debug.Log(
                            $"FALLBACK PATH FOUND | Position: {candidatePosition}"
                        );

                        return path;
                    }
                }
            }
        }

        return null;
    }

    ///=========================
    /// ATTACK
    ///=========================

    private void Attack()
    {
        if (currentAttackRange <= maxAttackRange)
        {

        }
    }
    
    ///=========================
    /// ANNIMATIONS
    ///=========================

    private void UpdateAnimation(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.001f)
            return;

        facingDirection = direction.normalized;

        if (thiefAnimator != null)
        {
            thiefAnimator.SetFloat("MoveX", direction.x);
            thiefAnimator.SetFloat("MoveY", direction.y);
        }

        // Flip sprite when moving horizontally.
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            thiefSprite.flipX = direction.x < 0;
        }

        RotateVisionArc();
    }

    private void SetMovingAnimation(bool moving)
    {
        if (thiefAnimator != null)
            thiefAnimator.SetBool("IsMoving", moving);

        if (!moving)
        {
            thiefSprite.flipX = false;

            // Snap facing direction to the nearest cardinal direction.
            if (Mathf.Abs(facingDirection.x) >
                Mathf.Abs(facingDirection.y))
            {
                facingDirection = new Vector2(
                    Mathf.Sign(facingDirection.x), 0);
            }
            else
            {
                facingDirection = new Vector2(
                    0, Mathf.Sign(facingDirection.y));
            }

            RotateVisionArc();
        }
    }

    private void RotateVisionArc()
    {
        if (visionArc == null)
            return;

        float angle = Mathf.Atan2(
            facingDirection.y,
            facingDirection.x
        ) * Mathf.Rad2Deg;

        visionArc.rotation = Quaternion.Euler(0, 0, angle);
    }

    // =========================
    // DEBUG
    // =========================

    private void OnDrawGizmosSelected()
    {
        Vector2 center = Application.isPlaying
            ? startingPosition
            : transform.position;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(center, patrolRadius);

        Gizmos.color = Color.indianRed;
        Gizmos.DrawWireSphere(center, maxAggroRange);

        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, movingAggroRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(destination, 0.15f);

        if (currentPath != null)
        {
            Gizmos.color = Color.cyan;

            for (int i = 0; i < currentPath.Count - 1; i++)
            {
                Gizmos.DrawLine(
                    currentPath[i],
                    currentPath[i + 1]
                );
            }
        }
    }
}