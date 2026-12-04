
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class ThieveBehavior : MonoBehaviour
{
    [Header("Patrol Settings")]
    [SerializeField] private float minWaitTime = 1f;
    [SerializeField] private float maxWaitTime = 3f;
    [SerializeField] private float hoverRange = 4f;
    [SerializeField] private float movementSpeed = 2f;

    [Header("Destination Settings")]
    [SerializeField] private int maxAttempts = 15;
    [SerializeField] private float destinationCheckRadius = 0.3f;
    [SerializeField] private LayerMask walls;

    [Header("Animation Settings")]
    [SerializeField] private Animator thiefAnimator;
    [SerializeField] private SpriteRenderer thiefSprite;


    [Header("References")]
    [SerializeField] private Transform visionArc;

    private Rigidbody2D rb;

    private Vector2 startingPosition;
    private Vector2 destination;
    private Vector2 movementDirection;
    private Vector2 facingDirection = Vector2.down;

    private bool isMoving = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        startingPosition = rb.position;

        SetFacingDirection(Vector2.down);
        SetMoving(false);

        StartCoroutine(PatrolRoutine());
    }

    private void FixedUpdate()
    {
        if (!isMoving)
            return;

        Vector2 direction = destination - rb.position;

        if (direction.magnitude <= 0.1f)
        {
            rb.linearVelocity = Vector2.zero;
            isMoving = false;
            SetMoving(false);
            return;
        }

        rb.linearVelocity = direction.normalized * movementSpeed;
    }

    private IEnumerator PatrolRoutine()
    {
        while (true)
        {
            // Idle for a random duration
            float waitTime = Random.Range(minWaitTime, maxWaitTime);

            SetMoving(false);
            rb.linearVelocity = Vector2.zero;

            yield return new WaitForSeconds(waitTime);

            // Find a valid destination
            if (FindDestination())
            {
                // Update facing direction
                SetFacingDirection(movementDirection);

                // Move towards destination
                isMoving = true;
                SetMoving(true);

                // Wait until destination is reached
                while (isMoving)
                {
                    yield return null;
                }
            }
        }
    }

    private bool FindDestination()
    {
        for (int i = 0; i < maxAttempts; i++)
        {
            Vector2 randomPoint =
                startingPosition +
                Random.insideUnitCircle * hoverRange;

            Collider2D obstacle = Physics2D.OverlapCircle(
                randomPoint,
                destinationCheckRadius,
                walls
            );

            if (obstacle != null)
                continue;

            destination = randomPoint;

            movementDirection =
                (destination - rb.position).normalized;

            return true;
        }

        return false;
    }

    private void SetFacingDirection(Vector2 direction)
    {
        if (direction == Vector2.zero)
            return;

        facingDirection = direction.normalized;

        thiefAnimator.SetFloat("MoveX", direction.x);
        thiefAnimator.SetFloat("MoveY", direction.y);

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

            // Snap facing direction to the closest axis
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
    }
}