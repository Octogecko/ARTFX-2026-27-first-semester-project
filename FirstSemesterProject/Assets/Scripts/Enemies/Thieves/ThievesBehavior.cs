using System.Collections;
using UnityEngine;

public class ThievesBehavior : MonoBehaviour
{
    [Header("Thief References")]
    [SerializeField] private Transform thiefTransform;
    [SerializeField] private Animator thiefAnimator;

    [Header("Movement Settings")]
    [SerializeField] private float movementSpeed = 2f;
    [SerializeField] private float movementDuration = 2f;
    [SerializeField] private float idleDuration = 2f;
    [SerializeField] private float returnSpeed = 3f;

    [Header("Attack Settings")]
    [SerializeField] private float attackDuration = 1f;

    private Vector3 originalPosition;

    private Vector2 facingDirection = Vector2.down;

    private void Start()
    {
        originalPosition = thiefTransform.position;

        SetFacingDirection(Vector2.down);

        StartCoroutine(BehaviorLoop());
    }

    private IEnumerator BehaviorLoop()
    {
        while (true)
        {
            // Initial idle
            yield return StartCoroutine(Idle());

            // UP
            yield return StartCoroutine(PerformAction(Vector2.up));

            // LEFT
            yield return StartCoroutine(PerformAction(Vector2.left));

            // DOWN
            yield return StartCoroutine(PerformAction(Vector2.down));

            // RIGHT
            yield return StartCoroutine(PerformAction(Vector2.right));
        }
    }

    private IEnumerator PerformAction(Vector2 direction)
    {
        // Move towards the direction
        SetFacingDirection(direction);
        SetMoving(true);

        Vector3 targetPosition = originalPosition +
            (Vector3)(direction * movementSpeed * movementDuration);

        float timer = 0f;

        while (timer < movementDuration)
        {
            thiefTransform.position = Vector3.MoveTowards(
                thiefTransform.position,
                targetPosition,
                movementSpeed * Time.deltaTime
            );

            timer += Time.deltaTime;
            yield return null;
        }

        // Make sure we reach the target
        thiefTransform.position = targetPosition;

        // Attack
        SetMoving(false);
        thiefAnimator.SetTrigger("Attack");

        yield return new WaitForSeconds(attackDuration);

        // Idle after attack
        yield return StartCoroutine(Idle());

        // Return to original position
        SetMoving(true);
        SetFacingDirection(-direction);

        while (Vector3.Distance(thiefTransform.position, originalPosition) > 0.01f)
        {
            thiefTransform.position = Vector3.MoveTowards(
                thiefTransform.position,
                originalPosition,
                returnSpeed * Time.deltaTime
            );

            yield return null;
        }

        thiefTransform.position = originalPosition;

        SetMoving(false);
    }

    private IEnumerator Idle()
    {
        SetMoving(false);
        yield return new WaitForSeconds(idleDuration);
    }

    private void SetFacingDirection(Vector2 direction)
    {
        facingDirection = direction;

        thiefAnimator.SetFloat("DirectionX", facingDirection.x);
        thiefAnimator.SetFloat("DirectionY", facingDirection.y);
    }

    private void SetMoving(bool moving)
    {
        thiefAnimator.SetBool("IsMoving", moving);
    }
}