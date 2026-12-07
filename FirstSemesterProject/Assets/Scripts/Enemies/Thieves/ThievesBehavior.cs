using System.Collections;
using System.Collections.Generic;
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
    [SerializeField] private Pathfinding pathfinding;
    [SerializeField] private float waypointReachDistance = 0.15f;
    [SerializeField] private float pathRefreshInterval = 0.5f;

    private float nextPathRefresh;

    [Header("Wall Settings")]
    [SerializeField] private LayerMask walls;

    [Header("Animation Settings")]
    [SerializeField] private Animator thiefAnimator;
    [SerializeField] private SpriteRenderer thiefSprite;
    [SerializeField] private Transform visionArc;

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
        if (isMoving)
            MoveAlongPath();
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

            if (!FindDestination())
                continue;

            isMoving = true;

            while (isMoving)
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

    private void MoveAlongPath()
    {
        if (Time.time >= nextPathRefresh)
        {
            RefreshPath();

            if (currentPath == null || currentPath.Count == 0)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }
        }
        if (currentPath == null || currentPath.Count == 0)
        {
            StopMovement();
            return;
        }

        // Skip waypoints already reached.
        while (currentWaypoint < currentPath.Count &&
               Vector2.Distance(
                   rb.position,
                   currentPath[currentWaypoint]
               ) <= waypointReachDistance)
        {
            currentWaypoint++;
        }

        // Destination reached.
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
            rb.linearVelocity = direction * movementSpeed;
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