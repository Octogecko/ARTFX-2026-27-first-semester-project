using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class DjinnBehaviour : MonoBehaviour
{
    [Header("Roam Settings")]
    [SerializeField] private float movementSpeed = 3f;
    [SerializeField] private float patrolRadius = 5f;
    [SerializeField] private float patrolStepDistance = 3f;
    [SerializeField] private float minWaitTime = 1f;
    [SerializeField] private float maxWaitTime = 3f;
    [SerializeField] private int maxAttempts = 20;

    [Header("Pathfinding")]
    [SerializeField] private Pathfinding pathfinding;
    [SerializeField] private float waypointReachDistance = 0.15f;
    [SerializeField] private float pathRefreshInterval = 0.5f;

    [Header("Wall Settings")]
    [SerializeField] private LayerMask walls;

    [Header("Animation Settings")]
    [SerializeField] private Animator thiefAnimator;
    [SerializeField] private SpriteRenderer thiefSprite;

    private Rigidbody2D rb;
    private CapsuleCollider2D capsuleCollider;

    private Vector2 startingPosition;
    private Vector2 destination;

    private List<Vector2> currentPath;
    private int currentWaypoint;
    private float nextPathRefresh;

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

        StartCoroutine(RoamRoutine());
    }

    private void FixedUpdate()
    {
        if (isMoving)
            MoveAlongPath(movementSpeed);
    }

    // =========================
    // ROAMING
    // =========================

    private IEnumerator RoamRoutine()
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

            // Wait until MoveAlongPath() finishes the trip.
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

            // Keep destination inside the original roam circle.
            if (Vector2.Distance(randomPoint, startingPosition) > patrolRadius)
                continue;

            // Check destination against the actual capsule.
            Collider2D obstacle = Physics2D.OverlapCapsule(
                randomPoint + (Vector2)transform.TransformVector(capsuleCollider.offset),
                Vector2.Scale(capsuleCollider.size, transform.lossyScale),
                capsuleCollider.direction,
                rb.rotation,
                walls
            );

            if (obstacle != null)
                continue;

            List<Vector2> path = pathfinding.FindPath(rb.position, randomPoint);

            if (path == null || path.Count == 0)
                continue;

            destination = randomPoint;
            currentPath = path;
            currentWaypoint = 0;
            nextPathRefresh = Time.time + pathRefreshInterval;
            return true;
        }

        return false;
    }

    // =========================
    // PATH MOVEMENT
    // =========================

    private void RefreshPath()
    {
        currentPath = pathfinding.FindPath(rb.position, destination);
        currentWaypoint = 0;
        nextPathRefresh = Time.time + pathRefreshInterval;
    }

    private void MoveAlongPath(float speed)
    {
        if (Time.time >= nextPathRefresh)
            RefreshPath();

        if (currentPath == null || currentPath.Count == 0)
        {
            StopMovement();
            return;
        }

        // Skip reached waypoints.
        while (currentWaypoint < currentPath.Count &&
               Vector2.Distance(rb.position, currentPath[currentWaypoint]) <= waypointReachDistance)
        {
            currentWaypoint++;
        }

        // Path completed.
        if (currentWaypoint >= currentPath.Count)
        {
            StopMovement();
            return;
        }

        Vector2 direction = currentPath[currentWaypoint] - rb.position;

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

    // =========================
    // ANIMATIONS
    // =========================

    private void UpdateAnimation(Vector2 direction)
    {
        if (thiefAnimator != null)
        {
            thiefAnimator.SetFloat("MoveX", direction.x);
            thiefAnimator.SetFloat("MoveY", direction.y);
        }

        // Flip sprite when moving horizontally.
        if (thiefSprite != null &&
            Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            thiefSprite.flipX = direction.x < 0;
        }
    }

    private void SetMovingAnimation(bool moving)
    {
        if (thiefAnimator != null)
            thiefAnimator.SetBool("IsMoving", moving);
    }

    // =========================
    // DEBUG
    // =========================

    private void OnDrawGizmosSelected()
    {
        Vector2 center = Application.isPlaying
            ? startingPosition
            : (Vector2)transform.position;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(center, patrolRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(destination, 0.15f);

        if (currentPath != null)
        {
            Gizmos.color = Color.cyan;

            for (int i = 0; i < currentPath.Count - 1; i++)
                Gizmos.DrawLine(currentPath[i], currentPath[i + 1]);
        }
    }
}