
using UnityEngine;

public class ThiefVision : MonoBehaviour
{
    [Header("Vision Cone")]
    [SerializeField] private float visionRadius = 5f;
    [SerializeField, Range(0, 360)]
    private float visionAngle = 90f;

    [Header("Proximity Detection")]
    [SerializeField] private float proximityRadius = 1.5f;

    [Header("References")]
    [SerializeField] private Transform visionDirection;
    [SerializeField] private LayerMask playerLayer;

    private bool playerDetected;

    private void Update()
    {
        Collider2D player = Physics2D.OverlapCircle(
            transform.position,
            proximityRadius,
            playerLayer
        );

        if (player != null)
        {
            DetectPlayer(player.transform);
            return;
        }

        Collider2D[] players = Physics2D.OverlapCircleAll(
            transform.position,
            visionRadius,
            playerLayer
        );

        foreach (Collider2D target in players)
        {
            Vector2 direction =
                ((Vector2)target.transform.position -
                 (Vector2)transform.position).normalized;

            Vector2 forward = visionDirection.right;

            float angle = Vector2.Angle(forward, direction);

            if (angle <= visionAngle / 2f)
            {
                DetectPlayer(target.transform);
                return;
            }
        }

        playerDetected = false;
    }

    private void DetectPlayer(Transform player)
    {
        if (playerDetected)
            return;

        playerDetected = true;

        Debug.Log("THIEF DETECTED PLAYER!");

        if (thief != null)
            thief.StartChasing(player);

        // We'll connect this to the chase state next.
    }
    private ThieveBehavior thief;

    private void Awake()
    {
        thief = GetComponent<ThieveBehavior>();
    }

    private void OnDrawGizmosSelected()
    {
        // Proximity circle
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, proximityRadius);

        // Vision radius
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, visionRadius);

        if (visionDirection == null)
            return;

        Vector3 forward = visionDirection.right;

        Vector3 left = Quaternion.Euler(
            0, 0, visionAngle / 2f) * forward;

        Vector3 right = Quaternion.Euler(
            0, 0, -visionAngle / 2f) * forward;

        Gizmos.color = Color.red;

        Gizmos.DrawLine(
            transform.position,
            transform.position + left * visionRadius
        );

        Gizmos.DrawLine(
            transform.position,
            transform.position + right * visionRadius
        );
    }
}