using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ThieveBehavior : MonoBehaviour
{
    [Header("Patrol Settings")]
    [SerializeField] private float minWaitTime = 1f;
    [SerializeField] private float maxWaitTime = 3f;
    [SerializeField] private float hoverRange = 4f;
    [SerializeField] private float movementSpeed = 2f;
    [SerializeField] private float patrolStepDistance = 3f;

    [Header("Destination Settings")]
    [SerializeField] private int maxAttempts = 15;
    [SerializeField] private float destinationCheckRadius = 0.3f;
    [SerializeField] private LayerMask walls;

    [Header("Aggro Settings")]
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float maxAggroRange = 7f;
    [SerializeField] private float returnSpeed = 2.5f;

    [Header("Pathfinding")]
    [SerializeField] private Pathfinding thieftPathFinding;
    [SerializeField] private float pathUpdateInterval = 0.25f;
    [SerializeField] private float waypointReachDistance = 0.1f;
    private Vector2 lastPathTargetPosition;
    [SerializeField] private float targetRepathDistance = 0.5f;

    private List<Vector2> currentPath;
    private int currentWaypoint;
    private float nextPathUpdate;

    [Header("Animation Settings")]
    [SerializeField] private Animator thiefAnimator;
    [SerializeField] private SpriteRenderer thiefSprite;

    [Header("References")]
    [SerializeField] private Transform visionArc;

    private Rigidbody2D rb;

    [Header("Movement Recovery")]
    [SerializeField] private float stuckCheckInterval = 0.5f;
    [SerializeField] private float minimumMovementDistance = 0.05f;

    private Vector2 lastCheckedPosition;
    private float stuckTimer;

    private Vector2 startingPosition;
    private Vector2 destination;
    private Vector2 movementDirection;
    private Vector2 facingDirection = Vector2.down;

    private Transform playerTarget;

    private bool isMoving = false;
    private bool isChasing = false;

    private Coroutine patrolCoroutine;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        startingPosition = rb.position;

        SetFacingDirection(Vector2.down);
        SetMoving(false);

        patrolCoroutine = StartCoroutine(PatrolRoutine());
    }

    private bool IsStuck()
    {
        stuckTimer += Time.fixedDeltaTime;
        if (stuckTimer < stuckCheckInterval)
            return false;

        float distanceMoved =
            Vector2.Distance(rb.position, lastCheckedPosition);

        lastCheckedPosition = rb.position;
        stuckTimer = 0f;

        return distanceMoved < minimumMovementDistance;
    }

    private void ResetMovementPath()
    {
        rb.linearVelocity = Vector2.zero;

        currentPath = null;
        currentWaypoint = 0;

        isMoving = false;

        SetMoving(false);
    }

    private void FixedUpdate()
    {
        // CHASE
        if (isChasing)
        {
            if (playerTarget == null ||
                Vector2.Distance(rb.position, playerTarget.position) > maxAggroRange)
            {
                StopChasing();
            }
            else
            {
                ChasePlayer();
                return;
            }
        }

        // PATROL
        if (isMoving)
        {
            MoveAlongPath(movementSpeed);
        }
    }

    private bool MoveAlongPath(float speed)
    {
        if (currentPath == null || currentPath.Count == 0)
        {
            rb.linearVelocity = Vector2.zero;

            if (IsStuck())
            {
                ResetMovementPath();
                return true;
            }
            stuckTimer = 0f;
            lastCheckedPosition = rb.position;

            currentPath = null;
            currentWaypoint = 0;
            isMoving = false;

            SetMoving(false);
            return true;
        }

        while (currentWaypoint < currentPath.Count &&
               Vector2.Distance(rb.position, currentPath[currentWaypoint])
               <= waypointReachDistance)
        {
            currentWaypoint++;
        }

        if (currentWaypoint >= currentPath.Count)
        {
            rb.linearVelocity = Vector2.zero;

            currentPath = null;
            currentWaypoint = 0;

            isMoving = false;

            SetMoving(false);

            return true;
        }

        Vector2 targetPosition = currentPath[currentWaypoint];

        Vector2 direction = targetPosition - rb.position;

        float distance = direction.magnitude;

        if (distance > 0.001f)
        {
            direction.Normalize();

            float actualSpeed = Mathf.Min(speed, distance / Time.fixedDeltaTime);

            rb.linearVelocity = direction * actualSpeed;
        }

        SetFacingDirection(direction);
        SetMoving(true);

        return false;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log(
            $"THIEF COLLISION: {collision.gameObject.name}"
        );

        Debug.Log(
            $"Current waypoint: {currentWaypoint}, " +
            $"Path count: {currentPath?.Count ?? 0}"
        );
    }

    // =========================
    // AGGRO
    // =========================

    public void StartChasing(Transform player)
    {
        if (player == null)
            return;

        playerTarget = player;

        isChasing = true;
        isMoving = false;

        currentPath = null;
        currentWaypoint = 0;

        nextPathUpdate = 0f;

        rb.linearVelocity = Vector2.zero;

        stuckTimer = 0f;
        lastCheckedPosition = rb.position;

        SetMoving(false);
    }

    private void ChasePlayer()
    {
        bool targetMoved =
            Vector2.Distance(
                playerTarget.position,
                lastPathTargetPosition
            ) >= targetRepathDistance;

        if (Time.time >= nextPathUpdate &&
            (currentPath == null || targetMoved))
        {
            nextPathUpdate = Time.time + pathUpdateInterval;

            lastPathTargetPosition = playerTarget.position;

            currentPath = thieftPathFinding.FindPath(
                rb.position,
                playerTarget.position
            );

            currentWaypoint = 0;
        }

        if (currentPath == null)
        {
            rb.linearVelocity = Vector2.zero;
            SetMoving(false);
            return;
        }

        MoveAlongPath(chaseSpeed);
    }

    private void StopChasing()
    {
        isChasing = false;
        playerTarget = null;

        // Discard the chase path.
        currentPath = null;
        currentWaypoint = 0;

        // Stop immediately.
        rb.linearVelocity = Vector2.zero;

        isMoving = false;

        // Allow the patrol routine to select a new destination.
        stuckTimer = 0f;
        lastCheckedPosition = rb.position;

        SetMoving(false);
    }

    // =========================
    // PATROL
    // =========================

    private IEnumerator PatrolRoutine()
    {
        while (true)
        {
            // Wait while chasing.
            if (isChasing)
            {
                yield return null;
                continue;
            }

            // Idle at the current position.
            rb.linearVelocity = Vector2.zero;
            SetMoving(false);

            yield return new WaitForSeconds(
                Random.Range(minWaitTime, maxWaitTime)
            );

            if (isChasing)
                continue;

            // Find a new destination from CURRENT position.
            if (!FindDestination())
                continue;

            isMoving = true;
            SetMoving(true);

            while (isMoving && !isChasing)
            {
                yield return null;
            }
        }
    }

    private bool FindDestination()
    {
        for (int i = 0; i < maxAttempts; i++)
        {
            // Generate a destination around the thief's CURRENT position.
            Vector2 randomPoint =
                rb.position +
                Random.insideUnitCircle * patrolStepDistance;

            // Keep the destination inside the original patrol circle.
            if (Vector2.Distance(randomPoint, startingPosition) > hoverRange)
                continue;

            Collider2D obstacle = Physics2D.OverlapCircle(
                randomPoint,
                destinationCheckRadius,
                walls
            );

            if (obstacle != null)
                continue;

            List<Vector2> path = thieftPathFinding.FindPatrolPath(
                rb.position,
                randomPoint,
                startingPosition,
                hoverRange
            );

            if (path == null || path.Count == 0)
                continue;

            destination = path[path.Count - 1];

            currentPath = path;
            currentWaypoint = 0;

            movementDirection =
                (currentPath[0] - rb.position).normalized;

            // Reset stuck detection for the new journey.
            stuckTimer = 0f;
            lastCheckedPosition = rb.position;

            return true;
        }

        return false;
    }

    // =========================
    // ANIMATION
    // =========================

    private void SetFacingDirection(Vector2 direction)
    {
        if (direction == Vector2.zero)
            return;

        facingDirection = direction.normalized;

        if (thiefAnimator != null)
        {
            thiefAnimator.SetFloat("MoveX", direction.x);
            thiefAnimator.SetFloat("MoveY", direction.y);
        }

        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            thiefSprite.flipX = direction.x < 0;
        }

        RotateVisionArc();
    }

    private void SetMoving(bool moving)
    {
        if (thiefAnimator != null)
            thiefAnimator.SetBool("IsMoving", moving);

        if (!moving)
        {
            thiefSprite.flipX = false;

            if (Mathf.Abs(facingDirection.x) > Mathf.Abs(facingDirection.y))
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Vector3 center = Application.isPlaying
            ? (Vector3)startingPosition
            : transform.position;

        Gizmos.DrawWireSphere(center, hoverRange);

        if (Application.isPlaying)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(destination, 0.15f);
        }
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, maxAggroRange);
    }
}